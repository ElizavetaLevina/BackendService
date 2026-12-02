using BackendService.API.Options;
using BackendService.API.Validators;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace BackendService.API.Configurations;

/// <summary>
/// Конфигурация Kafka
/// </summary>
public static class ConfigureServicesKafka
{
    /// <summary>
    /// Регистрирует options, валидатор, клиентов Kafka
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    /// <param name="configuration">Конфигурация приложения</param>
    /// <param name="isInDocker">Запущено ли приложение в Docker-контейнере</param>
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration, bool isInDocker)
    {
        services.AddSingleton<IValidateOptions<KafkaOptions>, KafkaOptionsValidator>();
        services.AddSingleton<IValidateOptions<TopicsOptions>, TopicsOptionsValidator>();

        services.AddOptions<KafkaOptions>()
            .Bind(configuration.GetSection("Kafka"))
            .ValidateOnStart();

        services.PostConfigure<KafkaOptions>(options =>
        {
            options.BootstrapServers = isInDocker ? options.BootstrapServersDocker : options.BootstrapServersLocal;
        });
        
        services.AddOptions<TopicsOptions>()
            .Bind(configuration.GetSection("Topics"))
            .ValidateOnStart();

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<KafkaOptions>>().Value;
            options.Consumer.BootstrapServers = options.BootstrapServers;

            return new ConsumerBuilder<string, string>(options.Consumer)
                .SetKeyDeserializer(Deserializers.Utf8)
                .SetValueDeserializer(Deserializers.Utf8)
                .Build();
        });

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<KafkaOptions>>().Value;
            options.Producer.BootstrapServers = options.BootstrapServers;

            return new ProducerBuilder<string, string>(options.Producer)
                .SetKeySerializer(Serializers.Utf8)
                .SetValueSerializer(Serializers.Utf8)
                .Build();
        });
    }
}