using FluentValidation.Results;

namespace BackendService.BLL.Extensions;

public static class ValidationExtensions
{
    public static Dictionary<string, string[]> ToErrorDictionary(this IList<ValidationFailure> errors)
    {
        return errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );
    }
}
