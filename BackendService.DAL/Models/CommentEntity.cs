namespace BackendService.DAL.Models
{
    /// <summary>
    /// Комментарий к посту
    /// </summary>
    public class CommentEntity
    {
        /// <summary>
        /// Уникальный идентификатор
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор комментария
        /// </summary>
        public int CommentId { get; set; }

        /// <summary>
        /// Текст комментария
        /// </summary>
        public required string Content { get; set; }

        /// <summary>
        /// Автор комментария
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Ссылка на пост
        /// </summary>
        public int PostId { get; set; }

        /// <summary>
        /// Ссылка на родительский комментарий
        /// </summary>
        public int? ParentCommentId { get; set; }

        /// <summary>
        /// Идентификатор сообщения
        /// </summary>
        public Guid MessageId { get; set; }

        /// <summary>
        /// Дата создания комментария
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Дата обновления комментария
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Удалён ли комментарий
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// Пост
        /// </summary>
        public virtual PostEntity Post { get; set; } = null!;

        /// <summary>
        /// Родительский комментарий
        /// </summary>
        public CommentEntity? ParentComment { get; set; }

        /// <summary>
        /// Список с ответами на этот комментарий
        /// </summary>
        public ICollection<CommentEntity> Replies { get; set; } = new List<CommentEntity>();
    }
}