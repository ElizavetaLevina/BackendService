using BackendService.Common.DTO;
using FluentValidation;

namespace BackendService.BLL.Validators;

public class TopHeadlinesSourceDTOValidator : AbstractValidator<TopHeadlinesSourceDTO>
{
	public TopHeadlinesSourceDTOValidator()
	{
		RuleFor(c => c)
			.Must(c => !(c.Country is null && c.Category is null && c.Sources is null && c.Keyword is null))
			.WithMessage("Не указано ни одного параметра");

        RuleFor(c => c)
            .Must(c => !(c.Sources is not null && (c.Country is not null || c.Category is not null)))
            .WithMessage("Параметр sources нельзя использовать совместно с параметром country и category");

        RuleFor(c => c.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Размер страницы должен быть от 1 до 100");

        RuleFor(c => c.Country)
            .Length(2).WithMessage("Код страны должен состоять из 2 букв")
            .When(c => c.Country is not null);
	}
}
