namespace BackendService.API.Options;

/// <summary>
/// Настройки топиков Kafka
/// </summary>
public class TopicsOptions
{
	/// <summary>
	/// Имя секции в appsettings.json
	/// </summary>
    public const string SectionName = "Topics";
    
    /// <summary>
    /// Название топика для получения комментариев
    /// </summary>
    public string CommentsToPosts { get; set; } = string.Empty;

    /// <summary>
    /// Названия DLQ-топика для сообщений, которые не удалось обработать
    /// </summary>
    public string CommentsToPostsDlq { get; set; } = string.Empty;
}
