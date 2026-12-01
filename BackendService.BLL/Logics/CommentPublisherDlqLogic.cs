using BackendService.BLL.Interfaces;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;

namespace BackendService.BLL.Logics;

public class CommentPublisherDlqLogic(
    IProducer<string, string> producer,
    ILogger<CommentPublisherDlqLogic> logger
) : ICommentPublisherDlqLogic
{
    private readonly IProducer<string, string> _producer = producer;
    private readonly ILogger<CommentPublisherDlqLogic> _logger = logger;

	public async Task<bool> PublishCommentDlq(string? key, string value, string topic, CancellationToken token = default)
	{
        try {
            await _producer.ProduceAsync(
                topic,
                new Message<string, string> { Key = key, Value = value }, token);
            return true;
        }
        catch (Exception ex)
        {
           _logger.LogError(ex, "Не удалось отправить сообщение в DLQ");
            return false;
        }
	}
}