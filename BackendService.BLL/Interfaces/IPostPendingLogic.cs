using BackendService.Common.DTO;
using Shared.Contracts.DTO;

namespace BackendService.BLL.Interfaces
{
    public interface IPostPendingLogic
    {
        /// <summary>
        /// Получение постов на модерации
        /// </summary>
        /// <param name="token">Токен отмены</param>
        /// <returns>Список постов</returns>
        Task<List<PostPendingViewDTO>> GetPostsPending(CancellationToken token = default);

        /// <summary>
        /// Добавление поста на модерацию
        /// </summary>
        /// <param name="postPending">Пост для добавления</param>
        /// <param name="userId">Идентификатор пользователя</param>
		/// <param name="token">Токен отмены</param>
        /// <returns>Добавленный пост</returns>
        Task<PostPendingEditDTO> SavePostPending(PostPendingEditDTO postPending, Guid userId, CancellationToken token = default);

        /// <summary>
        ///  Одобряет пост после проверки сервисом модерации
        /// </summary>
        /// <param name="postPendingId">Идентификатор поста для удаления</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат одобрения</returns>
        Task<bool> TryApprovePost(int postPendingId, CancellationToken token = default);

        /// <summary>
        /// Отклоняет пост после проверки сервисом модерации
        /// </summary>
        /// <param name="postModeratedEvent">Событие с результатом модерации</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат отклонения</returns>
        Task<bool> TryRejectPost(PostModeratedEvent postModeratedEvent, CancellationToken token = default);
    }
}
