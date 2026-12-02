using System.Text.Json;
using BackendService.API.Options;
using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using Npgsql;
using Shared.Contracts.Extensions;

namespace BackendService.API.HostedServices;

public class CommentConsumerService(
	IServiceProvider serviceProvider,
	IConsumer<string, string> consumer,
	IOptions<CommentConsumerOptions> optionsConsumer,
	IOptions<TopicsOptions> optionsTopics,
	ILogger<CommentConsumerService> logger
) : BackgroundService
{
	private readonly IServiceProvider _serviceProvider = serviceProvider;
	private readonly IConsumer<string, string> _consumer = consumer;
	private readonly IOptions<CommentConsumerOptions> _optionsConsumer = optionsConsumer;
	private readonly IOptions<TopicsOptions> _optionsTopics = optionsTopics;
	private readonly ILogger<CommentConsumerService> _logger = logger;

	protected override async Task ExecuteAsync(CancellationToken token)
	{
		_consumer.Subscribe(_optionsTopics.Value.CommentsToPosts);
		await Task.Yield();

		try
		{
			var attempts = new Dictionary<TopicPartition, (Offset Offset, int Count)>();

			while (!token.IsCancellationRequested)
			{
				ConsumeResult<string, string>? consumeResult = null;

				try
				{
					consumeResult = _consumer.Consume(token);
				}
				catch (ConsumeException ex) when (
					!ex.Error.IsFatal && 
					(ex.Error.Code is ErrorCode.Local_Transport or ErrorCode.Local_TimedOut or ErrorCode.Local_AllBrokersDown or ErrorCode.UnknownTopicOrPart)
				)
				{
					_logger.LogError(ex, "Ошибка чтения сообщения из Kafka");

					await Task.Delay(TimeSpan.FromSeconds(_optionsConsumer.Value.DelaySeconds), token);
					continue;
				}

				if (consumeResult is null)
					continue;

				var processed = await ProcessMessageAsync(consumeResult, attempts, token);

				if (processed)
				{
					attempts.Remove(consumeResult.TopicPartition);
					try
					{
						_consumer.Commit(consumeResult);
					}
					catch (KafkaException ex) when (!ex.Error.IsFatal)
					{
						_logger.LogError(ex, "Не удалось подтвердить offset {TopicPartitionOffset}", consumeResult.TopicPartitionOffset);
					}
				}
				else
				{
					_consumer.Seek(consumeResult.TopicPartitionOffset);
					await Task.Delay(TimeSpan.FromSeconds(_optionsConsumer.Value.DelaySeconds), token);
				}
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			// Остановка фонового сервиса
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Ошибка фонового сервиса Kafka");
			throw;
		}
		finally
		{
			_consumer.Close();
		}
	}

	/// <summary>
    /// Обработка сообщения с повторными попытками и отправкой в DLQ при необходимости
    /// </summary>
    /// <returns>
	/// true — сообщение успешно обработано или отправлено в DLQ
	/// false — требуется повторная обработка сообщения
	/// </returns>
    private async Task<bool> ProcessMessageAsync(
        ConsumeResult<string, string> consumeResult,
        Dictionary<TopicPartition, (Offset Offset, int Count)> attempts,
        CancellationToken token)
    {
        using var scope = _serviceProvider.CreateScope();
		Exception exception;
		var attemptsCount = 1;

        try
        {
            var logic = scope.ServiceProvider.GetRequiredService<ICommentConsumerLogic>();

            await logic.ConsumeComment(consumeResult.Message.Value, token);

            return true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Ошибка десериализации, сообщение отправляется в DLQ");
			exception = ex;
        }
		catch (Exception ex) when (IsTransientDatabaseError(ex))
		{
			_logger.LogWarning(ex, "Временная ошибка при работе с БД");
			return false;
		}
		catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обработке сообщения {MessageKey}", consumeResult.Message.Key);

            attemptsCount = attempts.TryGetValue(consumeResult.TopicPartition, out var value) && value.Offset == consumeResult.Offset
                ? value.Count + 1
                : 1;

            attempts[consumeResult.TopicPartition] = (consumeResult.Offset, attemptsCount);

            if (attemptsCount < _optionsConsumer.Value.MaxRetryAttempts)
                return false;

			exception = ex;
        }

        var dlqLogic = scope.ServiceProvider.GetRequiredService<ICommentPublisherDlqLogic>();

		var dlqMessageInfo = new DlqMessageInfoDTO(
            Key: consumeResult.Message.Key,
            Value: consumeResult.Message.Value,
            DlqTopic: _optionsTopics.Value.CommentsToPostsDlq,
            Topic: consumeResult.Topic,
            Partition: consumeResult.Partition,
            Offset: consumeResult.Offset,
            ErrorType: exception.GetType().Name,
            ErrorMessage: exception.GetDetailedMessage(),
            Attempts: attemptsCount
        );

        return await dlqLogic.PublishCommentDlq(dlqMessageInfo, token);
    }

	/// <summary>
	/// Проверяет, является ли ошибка базы данных временной
	/// </summary>
	/// <param name="exception">Ошибка</param>
	/// <returns>Результат проверки</returns>
	private static bool IsTransientDatabaseError(Exception exception)
	{
		Exception? current = exception;

		while (current is not null)
		{
			if (current is NpgsqlException { IsTransient: true })
				return true;

			current = current.InnerException;
		}

		return false;
	}
}