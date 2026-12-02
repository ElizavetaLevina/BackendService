using BackendService.API.Options;
using Microsoft.Extensions.Options;

namespace BackendService.API.Validators;

public class KafkaOptionsValidator : IValidateOptions<KafkaOptions>
{
    public ValidateOptionsResult Validate(string? name, KafkaOptions options)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.BootstrapServers))
            errors.Add("Kafka:BootstrapServers не заполнен");
        
        if (string.IsNullOrWhiteSpace(options.Consumer.ClientId))
            errors.Add("Kafka:Consumer:ClientId не заполнен");
        
        if (string.IsNullOrWhiteSpace(options.Consumer.GroupId))
            errors.Add("Kafka:Consumer:GroupId не заполнен");
        
        if (options.Consumer.MaxPollIntervalMs < options.Consumer.SessionTimeoutMs)
            errors.Add("Kafka:Consumer:MaxPollIntervalMs должен быть >= SessionTimeoutMs");

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}