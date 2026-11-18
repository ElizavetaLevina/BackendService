using BackendService.BLL.Consumers;
using MassTransit;
using Shared.Contracts.DTO;

namespace BackendService.API.Configurations
{
    public static class ConfigureServicesRabbitMQ
    {
        public static void ConfigureServices(IServiceCollection services, ConfigurationManager configuration, bool isInDocker)
        {
            services.AddMassTransit(c =>
            {
                c.AddConsumer<PostModeratedEventConsumer, PostModeratedEventConsumerDefinition>();

                c.UsingRabbitMq((context, cfg) =>
                {
                    var host = isInDocker ? configuration["RabbitMQ:HostDocker"] : configuration["RabbitMQ:HostLocal"];
                    cfg.Host($"rabbitmq://{host}:{configuration["RabbitMQ:Port"]}", x =>
                    {
                        x.Username(configuration["RabbitMQ:UserName"]);
                        x.Password(configuration["RabbitMQ:Password"]);
                    });
					cfg.Message<PostSubmittedForModeration>(x => x.SetEntityName("PostSubmittedForModeration"));
    				cfg.Message<PostModeratedEvent>(x => x.SetEntityName("PostModeratedEvent"));
                    cfg.ConfigureEndpoints(context);
                });
            })
			.AddMassTransitHostedService();
		}
    }
}
