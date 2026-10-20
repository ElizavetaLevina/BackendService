using BackendService.BLL.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;

namespace BackendService.BLL.Consumers
{
    public class PostModeratedEventConsumer(IPostPendingLogic postPendingLogic, ILogger<PostModeratedEventConsumer> logger) : IConsumer<PostModeratedEvent>
    {
        private readonly IPostPendingLogic _postPendingLogic = postPendingLogic;
        private readonly ILogger<PostModeratedEventConsumer> _logger = logger;

        public async Task Consume(ConsumeContext<PostModeratedEvent> context)
        {
            PostModeratedEvent message = context.Message ?? throw new InvalidOperationException("ConsumeContext.Message is null");

            if (message.Status == StatusModerationEnum.Approved)
            {
				var result = await _postPendingLogic.TryApprovePost(message.PendingId);
                if (result == false)
                    _logger.LogInformation("Пост с ID {PendingId} не найден и не может быть сохранен (MessageId: {MessageId})", message.PendingId, context.MessageId);
            }
            else
            {
                var result = await _postPendingLogic.TryRejectPost(message);
                if (result == false)
                    _logger.LogInformation("Пост с ID {PendingId} не найден при обновлении статуса (MessageId: {MessageId})", message.PendingId, context.MessageId);
            }
        }
    }
}
