using BackendService.Common.DTO;
using Microsoft.AspNetCore.Http;

namespace BackendService.BLL.Interfaces
{
    public interface IImageLogic
    {
        /// <summary>
        /// Получение списка картинок по идентификатору поста
        /// </summary>
        /// <param name="postId">Идентификатор поста</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Список картинок</returns>
        Task<List<ImageViewDTO>> GetPostImages(int postId, CancellationToken token = default);

        /// <summary>
        /// Удаление картинки
        /// </summary>
        /// <param name="imageId">Идентификатор картинки</param>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Задача удаления</returns>
        Task DeleteImage(int imageId, Guid userId, CancellationToken token = default);

        /// <summary>
        /// Загрузка картинки для поста
        /// </summary>
        /// <param name="image">Картинка для загрузки</param>
        /// <param name="postId">Идентификатор поста</param>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Идентификатор сохранённой картинки</returns>
        Task<int> SaveImage(IFormFile image, int postId, Guid userId, CancellationToken token = default);
    }
}
