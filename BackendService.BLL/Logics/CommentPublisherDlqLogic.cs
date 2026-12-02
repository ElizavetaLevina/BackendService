using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text;

namespace BackendService.BLL.Logics;

public class CommentPublisherDlqLogic(
    IProducer<string, string> producer,
    ILogger<CommentPublisherDlqLogic> logger
) : ICommentPublisherDlqLogic
{
    private readonly IProducer<string, string> _producer = producer;
    private readonly ILogger<CommentPublisherDlqLogic> _logger = logger;

	public async Task<bool> PublishCommentDlq(DlqMessageInfoDTO dlqMessageInfo, CancellationToken token = default)
	{
        try {

            var headers = new Headers
            {
                { "topic", Encoding.UTF8.GetBytes(dlqMessageInfo.DlqTopic) },
                { "partition", Encoding.UTF8.GetBytes(dlqMessageInfo.Partition.ToString()) },
                { "offset", Encoding.UTF8.GetBytes(dlqMessageInfo.Offset.ToString()) },
                { "error-type", Encoding.UTF8.GetBytes(dlqMessageInfo.ErrorType) },
                { "error-message", Encoding.UTF8.GetBytes(dlqMessageInfo.ErrorMessage) },
                { "attempts", Encoding.UTF8.GetBytes(dlqMessageInfo.Attempts.ToString()) },
                { "failed-at", Encoding.UTF8.GetBytes(DateTime.UtcNow.ToString("O")) }
            };
            
            await _producer.ProduceAsync(
                dlqMessageInfo.DlqTopic,
                new Message<string, string> { 
                    Key = dlqMessageInfo.Key, 
                    Value = dlqMessageInfo.Value,
                    Headers = headers
                }, token);
            return true;
        }
        catch (Exception ex)
        {
           _logger.LogError(ex, "Не удалось отправить сообщение в DLQ");
            return false;
        }
	}
}