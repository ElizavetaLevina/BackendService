using BackendService.BLL.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;

namespace BackendService.BLL.Consumers
{
    public class PostModeratedEventConsumer(IPostPendingLogic postPendingLogic, IProcessedMessageLogic messageLogic, IUnitOfWork unitOfWork, ILogger<PostModeratedEventConsumer> logger) : IConsumer<PostModeratedEvent>
    {
        private readonly IPostPendingLogic _postPendingLogic = postPendingLogic;
        private readonly IProcessedMessageLogic _messageLogic = messageLogic;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<PostModeratedEventConsumer> _logger = logger;

        public async Task Consume(ConsumeContext<PostModeratedEvent> context)
        {
            PostModeratedEvent message = context.Message ?? throw new InvalidOperationException("ConsumeContext.Message is null");

            if (context.MessageId == null)
            {
	            _logger.LogWarning("Пришло сообщение без MessageId, пропущено");
	            return;
            }
            
            if (await _messageLogic.HasMessage(context.MessageId.Value, context.CancellationToken))
            {
                _logger.LogInformation("Сообщение с MessageId: {MessageId} уже было обработано", context.MessageId);
                return;
            }
            
            await _unitOfWork.ExecuteInTransactionAsync(async() =>
            {
                if (message.Status == ModerationStatusEnum.Approved)
                {
                    var result = await _postPendingLogic.TryApprovePost(message.PendingId, context.CorrelationId, context.CancellationToken);
                    if (result == false)
                        _logger.LogInformation("Пост с ID {PendingId} не найден и не может быть сохранен (MessageId: {MessageId})", message.PendingId, context.MessageId);
                }
                else
                {
                    var result = await _postPendingLogic.TryRejectPost(message, context.CorrelationId, context.CancellationToken);
                    if (result == false)
                        _logger.LogInformation("Пост с ID {PendingId} не найден при обновлении статуса (MessageId: {MessageId})", message.PendingId, context.MessageId);
                }
                await _messageLogic.AddMessage(context.MessageId.Value, context.CancellationToken);
            }, context.CancellationToken);
        }
    }
}
