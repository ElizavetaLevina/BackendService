using BackendService.Common.DTO;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;

namespace BackendService.BLL.Interfaces
{
    public interface IPostPendingRepository
    {
        /// <summary>
        /// Получение постов на модерации
        /// </summary>
        /// <param name="token">Токен отмены</param>
        /// <returns>Список постов</returns>
        Task<List<PostPendingViewDTO>> GetPostsPending(CancellationToken token = default);

        /// <summary>
        /// Получение списка постов, не отправленных на модерацию
        /// </summary>
        /// <param name="token">Токен отмены</param>
        /// <returns>Список постов</returns>
        Task<List<PostPendingEditDTO>> GetPostsPendingNotPublishedBatch(CancellationToken token = default);

		/// <summary>
		/// Получение поста на модерации по идентификатору
		/// </summary>
		/// <param name="postPendingId">Идентификатор поста на модерации</param>
		/// <param name="token">Токен отмены</param>
		/// <returns>Пост</returns>
		Task<PostPendingViewDTO?> GetPostPendingById(int postPendingId, CancellationToken token = default);

        /// <summary>
        /// Получение статуса поста на модерации
        /// </summary>
        /// <param name="postPendingId">Идентификатор поста</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Статус</returns>
        Task<ModerationStatusEnum?> GetPostPendingStatus(int postPendingId, CancellationToken token = default);

        /// <summary>
        /// Возвращает идентификатор владельца поста, находящегося на модерации
        /// </summary>
        /// <param name="postPendingId">Идентификатор поста на модерации</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Идентификатор владельца поста</returns>
        Task<Guid?> GetUserIdByPostPendingId(int postPendingId, CancellationToken token = default);

        /// <summary>
        /// Удаления поста
        /// </summary>
        /// <param name="postPendingId">Идентификатор поста для удаления</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Удален ли пост</returns>
        Task<bool> DeletePostPending(int postPendingId, CancellationToken token = default);

        /// <summary>
        /// Добавление поста на модерацию
        /// </summary>
        /// <param name="postPending">Пост для добавления</param>
        /// <param name="userId">Автор поста</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Добавленный пост</returns>
        Task<PostPendingEditDTO?> SavePostPending(PostPendingEditDTO postPending, Guid userId, CancellationToken token = default);

        /// <summary>
        /// Обновляет результат модерации поста на основе полученного события
        /// </summary>
        /// <param name="postModeratedEvent">Событие с результатом модерации</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Обновлен ли результат модерации</returns>
        Task<bool> UpdateModerationResult(PostModeratedEvent postModeratedEvent, CancellationToken token = default);

        /// <summary>
        /// Обновление статуса постов, отправленных на модерацию
        /// </summary>
        /// <param name="postPendingIds">Идентификаторы постов</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Идентификаторы постов, у которых обновлён статус</returns>
        Task<HashSet<int>> UpdateStatusPublishedPosts(IReadOnlyCollection<int> postPendingIds, CancellationToken token = default);

        /// <summary>
        /// Увеличивает счетчик попыток отправления на модерацию
        /// </summary>
        /// <param name="postPendingId">Идентификаторы поста</param>
        /// <param name="maxRetries">Максимальное количество повторов</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Задача инкремента</returns>
        Task IncrementRetryCount(int postPendingId, int maxRetries = 5, CancellationToken token = default);
    }
}
