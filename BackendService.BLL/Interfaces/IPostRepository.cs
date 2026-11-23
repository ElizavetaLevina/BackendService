using BackendService.Common.DTO;

namespace BackendService.BLL.Interfaces
{
    public interface IPostRepository
    {
        /// <summary>
        /// Получение списка постов
        /// </summary>
        /// <param name="pageRequest">Параметры пагинации</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Список постов</returns>
        Task<PagedResult<PostDTO>> GetPosts(PageRequest pageRequest, CancellationToken token = default);

        /// <summary>
        /// Получение поста по идентификатору
        /// </summary>
        /// <param name="postId">Идентификатор поста</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Пост</returns>
        Task<PostDTO?> GetPostById(int postId, CancellationToken token = default);

        /// <summary>
        /// Удаление поста
        /// </summary>
        /// <param name="postId">Идентификатор поста</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Удален ли пост</returns>
        Task<bool> DeletePost(int postId, CancellationToken token = default);

        /// <summary>
        /// Сохранение поста
        /// </summary>
        /// <param name="post">Пост для сохранения</param>
        /// <param name="userId">Идентификатор пользователя</param>
		/// <param name="token">Токен отмены</param>
		/// <returns>Сохранен ли пост</returns>
        Task<bool> AddPost(PostEditDTO post, Guid userId, CancellationToken token = default);

		/// <summary>
		/// Возвращает идентификатор владельца поста
		/// </summary>
		/// <param name="postId">Идентификатор поста</param>
		/// <param name="token">Токен отмены</param>
		/// <returns>Идентификатор владельца поста</returns>
		Task<Guid?> GetUserIdByPostId(int postId, CancellationToken token = default);

        /// <summary>
        /// Проверяет, есть ли пост с таким id
        /// </summary>
        /// <param name="postId">Идентификатор поста</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат проверки</returns>
        Task<bool> PostExists(int postId, CancellationToken token = default);
    }
}
