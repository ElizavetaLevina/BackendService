using BackendService.API.Options;
using BackendService.BLL.Interfaces;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System.Text.Json;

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

        try {
            while(!token.IsCancellationRequested)
            {
                ConsumeResult<string, string>? consumeResult = null;

                try
                {
                    consumeResult = _consumer.Consume(token);

                    if (consumeResult is not null)
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var logic = scope.ServiceProvider.GetRequiredService<ICommentConsumerLogic>();
                        await logic.ConsumeComment(consumeResult.Message.Value, token);

                        _consumer.Commit(consumeResult);
                    }
                    
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    break;
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Ошибка дессериализации, сообщение пропускается");
                    _consumer.Commit();
                }
                catch (Exception ex)
                {
                    var messageId = consumeResult?.Message?.Key ?? "unknown";
                    _logger.LogError(ex, "Ошибка при обработке сообщения {MessageKey}", messageId);

                    if (consumeResult is not null)
                        _consumer.Seek(consumeResult.TopicPartitionOffset);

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
