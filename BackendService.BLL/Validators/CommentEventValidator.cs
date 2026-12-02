using FluentValidation;
using Shared.Contracts.DTO;

namespace BackendService.BLL.Validators;

public class CommentEventValidator : AbstractValidator<CommentEvent>
{
    public CommentEventValidator()
    {
        RuleFor(c => c.MessageId).NotEmpty().WithMessage("MessageId не может быть пустым");
        RuleFor(c => c.CommentId).GreaterThan(0).WithMessage("CommentId должен быть больше 0");
        RuleFor(c => c.Content).NotEmpty().WithMessage("Content не может быть пустым");
        RuleFor(c => c.UserId).NotEmpty().WithMessage("UserId не может быть пустым");
        RuleFor(c => c.PostId).GreaterThan(0).WithMessage("PostId должен быть больше 0");
        RuleFor(c => c.ParentCommentId).GreaterThan(0).WithMessage("ParentCommentId должен быть больше 0");
        RuleFor(c => c.CreatedAt).NotEmpty().WithMessage("CreatedAt не может быть пустым");
    }
}
