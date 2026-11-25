namespace BackendService.API.Options;

/// <summary>
/// Настройки фонового сервиса получения сообщений из очереди
/// </summary>
public class CommentConsumerOptions
{
    /// <summary>
	/// Имя секции в appsettings.json
	/// </summary>
	public const string SectionName = "CommentConsumer";
	
	/// <summary>
	/// Задержка перед следующей итерацией при пустой очереди или ошибке в секундах
	/// </summary>
	public int DelaySeconds { get; set; } = 5;
}