using BackendService.BLL.Extensions;
using BackendService.BLL.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared.Contracts.DTO;
using Shared.Contracts.Exceptions;
using System.Text.Json;
using ValidationException = Shared.Contracts.Exceptions.ValidationException;

namespace BackendService.BLL.Logics;

public class CommentConsumerLogic(
    ICommentRepository commentRepository,
    IProcessedMessageLogic messageLogic, 
    IUnitOfWork unitOfWork, 
    IValidator<CommentEvent> validator,
    ILogger<CommentConsumerLogic> logger
) : ICommentConsumerLogic
{
    private readonly ICommentRepository _commentRepository = commentRepository;
    private readonly IProcessedMessageLogic _messageLogic = messageLogic;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IValidator<CommentEvent> _validator = validator;
    private readonly ILogger<CommentConsumerLogic> _logger = logger;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

	public async Task ConsumeComment(string commentEvent, CancellationToken token = default)
	{
		var comment = JsonSerializer.Deserialize<CommentEvent>(commentEvent, _jsonOptions)
            ?? throw new JsonException("Сообщение из Kafka пустое");

        var result = await _validator.ValidateAsync(comment, token);
        if (!result.IsValid) throw new ValidationException(result.Errors.ToErrorDictionary());

        if (await _messageLogic.HasMessage(comment.MessageId, token))
        {
            _logger.LogInformation("Сообщение с MessageId: {MessageId} уже было обработано", comment.MessageId);
            return;
        }

        await _unitOfWork.ExecuteInTransactionAsync(async() =>
        {
            if (comment.IsDeleted == false)
            {
                var saved = await _commentRepository.SaveComment(comment, token);

                if (saved == true)
                    _logger.LogDebug("Комментарий {CommentId} успешно сохранён", comment.CommentId);
                else 
                    throw new NotFoundException($"Комментарий {comment.CommentId} не найден и не может быть сохранён");
                
            }
            else
            {
                var deleted = await _commentRepository.DeleteComment(comment.CommentId, token);

                if (deleted == true)
                    _logger.LogDebug("Комментарий {CommentId} успешно удалён", comment.CommentId);
                else 
                    throw new NotFoundException($"Комментарий {comment.CommentId} не найден и не может быть удалён");
            }
            await _messageLogic.AddMessage(comment.MessageId, token);
        }, token);         
	}
}
