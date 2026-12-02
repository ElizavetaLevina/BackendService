using BackendService.Common.DTO;
using FluentValidation;

namespace BackendService.BLL.Validators;

public class PostPendingEditDTOValidator : AbstractValidator<PostPendingEditDTO>
{
    public PostPendingEditDTOValidator()
    {
        RuleFor(c => c.Id).GreaterThanOrEqualTo(0).WithMessage("Id должен быть положительным числом");
        
        RuleFor(c => c.PostId).GreaterThanOrEqualTo(0).WithMessage("PostId должен быть положительным числом");

        RuleFor(c => c.TextPost).MaximumLength(200000).WithMessage("Длина поста не должна превышать 200 000 символов");
    }
}
