using BackendService.Common.DTO;

namespace BackendService.BLL.Interfaces
{
    public interface IImageRepository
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
        /// <param name="token">Токен отмены</param>
        /// <returns>Задача удаления</returns>
        Task DeleteImage(int imageId, CancellationToken token = default);

        /// <summary>
        /// Сохранение картинки
        /// </summary>
        /// <param name="data">Картинка в виде массива байтов</param>
        /// <param name="postId">Идентификатор поста</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Идентификатор сохранённой картинки</returns>
        Task<int> SaveImage(byte[] data, int postId, CancellationToken token = default);

        /// <summary>
        /// Возвращает идентификатор поста, которому принадлежит картинка
        /// </summary>
        /// <param name="imageId">Идентификатор картинки</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Идентификатор поста</returns>
        Task<int?> GetPostIdByImageId(int imageId, CancellationToken token = default);
    }
}
