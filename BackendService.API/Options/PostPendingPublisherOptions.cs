namespace BackendService.API.Options
{
    /// <summary>
    /// Настройки фонового сервиса отправки сообщений в очередь модерации
    /// </summary>
	public class PostPendingPublisherOptions
	{
		/// <summary>
		/// Имя секции в appsettings.json
		/// </summary>
		public const string SectionName = "PostPendingPublisher";
        
        /// <summary>
        /// Задержка перед следующей итерацией при пустой очереди или ошибке в секундах
        /// </summary>
        public int DelaySeconds { get; set; } = 5;
	}
}