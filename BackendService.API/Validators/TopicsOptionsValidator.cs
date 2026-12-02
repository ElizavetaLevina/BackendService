using BackendService.API.Options;
using Microsoft.Extensions.Options;

namespace BackendService.API.Validators;

public class TopicsOptionsValidator : IValidateOptions<TopicsOptions>
{
    public ValidateOptionsResult Validate(string? name, TopicsOptions options)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.CommentsToPosts))
            errors.Add("Topics:CommentsToPosts не заполнен");

        if(string.IsNullOrWhiteSpace(options.CommentsToPostsDlq))
            errors.Add("Topics:CommentsToPostsDlq не заполнен");

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}