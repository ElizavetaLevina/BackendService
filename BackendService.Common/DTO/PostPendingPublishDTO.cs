namespace BackendService.Common.DTO;

public class PostPendingPublishDTO
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ссылка на PostEntity
    /// </summary>
    public int? PostId { get; set; } = null;

    /// <summary>
    /// Название поста
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Текст поста
    /// </summary>
    public string TextPost { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор сообщения
    /// </summary>
    public Guid MessageId { get; set; }
}
