using BackendService.API.Options;
using BackendService.BLL.Interfaces;
using Microsoft.Extensions.Options;

namespace BackendService.API.HostedServices
{
	/// <summary>
	/// Фоновый процесс для отправки постов со статусом Pending в очередь модерации.
	/// Создаёт scope для получения Scoped-сервисов.
	/// </summary>
	/// <param name="serviceProvider">Провайдер сервисов для создания scope</param>
	/// <param name="options">Настройки задержки между итерациями</param>
	/// <param name="logger">Логгер</param>
	public class PostPendingPublisherHostedService(IServiceProvider serviceProvider, IOptions<PostPendingPublisherOptions> options, ILogger<PostPendingPublisherHostedService> logger) : BackgroundService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly IOptions<PostPendingPublisherOptions> _options = options;
		private readonly ILogger<PostPendingPublisherHostedService> _logger = logger;

		/// <summary>
		/// Основной цикл фонового процесса. Получает батч постов со статусом Pending и отправляет их в очередь модерации.
		/// При отсутствии постов или ошибке ждёт DelaySeconds секунд перед следующей итерацией.
		/// </summary>
		/// <param name="token">Токен отмены</param>
		/// <returns>Задача фонового процесса</returns>
		protected override async Task ExecuteAsync(CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				try
				{
					using var scope = _serviceProvider.CreateScope();
					var logic = scope.ServiceProvider.GetRequiredService<IPostPendingPublisherLogic>();

					var count = await logic.PublishMessage(token);

					if (count == 0)
						await Task.Delay(TimeSpan.FromSeconds(_options.Value.DelaySeconds), token);
				}
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
					break;
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Ошибка в фоновом процессе публикации");
                    await Task.Delay(TimeSpan.FromSeconds(_options.Value.DelaySeconds), token);
				}
			}
		}
	}
}
