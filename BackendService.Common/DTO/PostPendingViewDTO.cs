using Shared.Contracts.Enum;

namespace BackendService.Common.DTO
{
    public class PostPendingViewDTO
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
        /// Статус модерации
        /// </summary>
        public ModerationStatusEnum Status {get; set;}

        /// <summary>
        /// Статус сообщения
        /// </summary>
        public MessageStatusEnum MessageStatus { get; set; }

        /// <summary>
        /// Идентификатор сообщения
        /// </summary>
        public Guid MessageId { get; set; }

        /// <summary>
        /// Автор поста
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Дата создания и отправки на модерацию
        /// </summary>
        public DateTime DateCreate { get; set; }

        /// <summary>
        /// Дата завершения модерации
        /// </summary>
        public DateTime? DateModerate { get; set; } = null;

        /// <summary>
        /// Множество идентификаторов тегов
        /// </summary>
        public HashSet<int> TagIds { get; set; } = [];

        /// <summary>
        /// Множество идентификаторов картинок
        /// </summary>
        public HashSet<int> ImageIds { get; set; } = [];
    }
}
