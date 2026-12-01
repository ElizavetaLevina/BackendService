using System.Text.Json;
using BackendService.API.Options;
using BackendService.BLL.Interfaces;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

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
			var attempts = new Dictionary<TopicPartition, int>();

			while (!token.IsCancellationRequested)
			{
				ConsumeResult<string, string>? consumeResult = null;
				using var scope = _serviceProvider.CreateScope();

				try
				{
					consumeResult = _consumer.Consume(token);

					if (consumeResult is not null)
					{
						var logic = scope.ServiceProvider.GetRequiredService<ICommentConsumerLogic>();
						await logic.ConsumeComment(consumeResult.Message.Value, token);

						_consumer.Commit(consumeResult);
						attempts.Remove(consumeResult.TopicPartition);
					}
				}
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
					break;
				}
				catch (JsonException ex)
				{
					_logger.LogError(ex, "Ошибка десериализации, сообщение отправляется в DLQ");

					var dlqLogic = scope.ServiceProvider.GetRequiredService<ICommentPublisherDlqLogic>();
					if (await dlqLogic.PublishCommentDlq(consumeResult!.Message.Key, consumeResult.Message.Value, _optionsTopics.Value.CommentsToPostsDlq, token))
						_consumer.Commit(consumeResult);
					else
						_consumer.Seek(consumeResult.TopicPartitionOffset);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Ошибка при обработке сообщения {MessageKey}", consumeResult?.Message?.Key ?? "unknown");

					if (consumeResult is not null)
					{
						var tp = consumeResult.TopicPartition;
						attempts[tp] = attempts.TryGetValue(tp, out var value) ? value + 1 : 1;

						if (attempts[tp] >= _optionsConsumer.Value.MaxRetryAttempts)
						{
							var dlqLogic = scope.ServiceProvider.GetRequiredService<ICommentPublisherDlqLogic>();
							if (await dlqLogic.PublishCommentDlq(consumeResult.Message.Key, consumeResult.Message.Value, _optionsTopics.Value.CommentsToPostsDlq, token))
							{
								_consumer.Commit(consumeResult);
								attempts.Remove(tp);
							}
							else
							{
								_consumer.Seek(consumeResult.TopicPartitionOffset);
							}
						}
						else
						{
							_consumer.Seek(consumeResult.TopicPartitionOffset);
						}
					}

					await Task.Delay(TimeSpan.FromSeconds(_optionsConsumer.Value.DelaySeconds));
				}
			}
		}
		finally
		{
			_consumer.Close();
		}
	}
}