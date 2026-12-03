using BackendService.Common.DTO;
using Shared.Contracts.DTO;

namespace BackendService.BLL.Interfaces
{
    public interface IPostPendingLogic
    {
        /// <summary>
        /// Добавление поста на модерацию
        /// </summary>
        /// <param name="postPending">Пост для добавления</param>
        /// <param name="userId">Идентификатор пользователя</param>
		/// <param name="token">Токен отмены</param>
        /// <returns>Добавленный пост</returns>
        Task<PostPendingEditDTO> SavePostPending(PostPendingEditDTO postPending, Guid userId, CancellationToken token = default);

        /// <summary>
        /// Одобряет пост после проверки сервисом модерации.
        /// Метод должен вызываться только внутри транзакции!
        /// </summary>
        /// <param name="postPendingId">Идентификатор поста для удаления</param>
        /// <param name="correlationId">Идентификатор исходного сообщения</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат одобрения</returns>
        Task<bool> TryApprovePost(int postPendingId, Guid? correlationId, CancellationToken token = default);

        /// <summary>
        /// Отклоняет пост после проверки сервисом модерации.
        /// Метод должен вызываться только внутри транзакции!
        /// </summary>
        /// <param name="postModeratedEvent">Событие с результатом модерации</param>
        /// <param name="correlationId">Идентификатор исходного сообщения</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат отклонения</returns>
        Task<bool> TryRejectPost(PostModeratedEvent postModeratedEvent, Guid? correlationId, CancellationToken token = default);
    }
}
