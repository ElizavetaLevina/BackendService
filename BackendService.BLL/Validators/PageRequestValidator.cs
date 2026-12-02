using BackendService.Common.DTO;
using FluentValidation;

namespace BackendService.BLL.Validators;

public class PageRequestValidator : AbstractValidator<PageRequest>
{
    /// <summary>
    /// Максимально допустимый размер страницы
    /// </summary>
    public const int MaxPageSize = 100;

    public PageRequestValidator()
    {
        RuleFor(c => c.Page).GreaterThanOrEqualTo(1).WithMessage("Номер страницы должен быть положительным целым числом");

        RuleFor(c => c.PageSize).GreaterThanOrEqualTo(1).WithMessage("Размер страницы должен быть положительным целым числом");

        RuleFor(c => c.PageSize).LessThanOrEqualTo(MaxPageSize).WithMessage($"Размер страницы не должен превышать {MaxPageSize}");
    }
}
