using BackendService.Common.DTO;

namespace BackendService.BLL.Interfaces
{
    public interface INewsRepository
    {
        /// <summary>
        /// Получение новостей по параметрам
        /// </summary>
        /// <param name="topHeadlines">Параметры запроса</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Новости</returns>
        Task<NewsApiResponseDTO> GetTopHeadlines(TopHeadlinesSourceDTO topHeadlines, CancellationToken token = default);
    }
}
