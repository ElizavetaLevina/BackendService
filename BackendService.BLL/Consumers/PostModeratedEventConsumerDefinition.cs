using GreenPipes;
using MassTransit;
using MassTransit.ConsumeConfigurators;
using MassTransit.Definition;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BackendService.BLL.Consumers
{
	public class PostModeratedEventConsumerDefinition : ConsumerDefinition<PostModeratedEventConsumer>
	{
		public PostModeratedEventConsumerDefinition()
		{
			ConcurrentMessageLimit = 10; // ограничение числа сообщений, обрабатываемых потребителем параллельно
		}

		protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<PostModeratedEventConsumer> consumerConfigurator)
		{
			base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);

			endpointConfigurator.PrefetchCount = 20; // ограничение числа сообщений, которые брокер доставляет потребителю без подтверждения
            
            endpointConfigurator.UseMessageRetry(x =>
            {
                x.Intervals(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5));
				x.Handle<NpgsqlException>();
				x.Handle<TimeoutException>();
				x.Handle<DbUpdateException>();
            });
		}
	}
}