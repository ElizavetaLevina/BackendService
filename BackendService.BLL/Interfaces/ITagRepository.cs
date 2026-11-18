using BackendService.Common.DTO;

namespace BackendService.BLL.Interfaces
{
    public interface ITagRepository
    {
        /// <summary>
        /// Получение списка тегов
        /// </summary>
        /// <param name="page">Номер страницы (начиная с 1)</param>
        /// <param name="pageSize">Размер страницы</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Список тегов</returns>
        Task<PagedResult<TagEditDTO>> GetTags(int page, int pageSize, CancellationToken token = default);

        /// <summary>
        /// Получение тега по идентификатору
        /// </summary>
        /// <param name="tagId">Идентификатор тега</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Тег</returns>
        Task<TagEditDTO?> GetTagById(int tagId, CancellationToken token = default);

        /// <summary>
        /// Удаление тега
        /// </summary>
        /// <param name="tagId">Идентификатор тега</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Удален ли тег</returns>
        Task<bool> DeleteTag(int tagId, CancellationToken token = default);

        /// <summary>
        /// Сохранение тега
        /// </summary>
        /// <param name="tag">Тег для сохранения</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Сохранённый тег</returns>
        Task<TagEditDTO?> SaveTag(TagEditDTO tag, CancellationToken token = default);
    }
}
