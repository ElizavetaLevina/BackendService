using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using FluentValidation;
using MassTransit;
using Microsoft.Extensions.Caching.Memory;
using ValidationException = Shared.Contracts.Exceptions.ValidationException;
using BackendService.BLL.Extensions;

namespace BackendService.BLL.Logics
{
    public class NewsLogic(INewsRepository newsRepository, IMemoryCache memoryCache, IValidator<TopHeadlinesSourceDTO> validator) : INewsLogic
    {
        private readonly INewsRepository _newsRepository = newsRepository;
        private readonly IMemoryCache _memoryCache = memoryCache;
        private readonly IValidator<TopHeadlinesSourceDTO> _validator = validator;

        public async Task<NewsApiResponseDTO> GetTopHeadlines(TopHeadlinesSourceDTO topHeadlines, CancellationToken token = default)
        {
            var result = await _validator.ValidateAsync(topHeadlines, token);
            if (!result.IsValid) throw new ValidationException(result.Errors.ToErrorDictionary());

            var cacheKey = GenerateCacheKey(topHeadlines);

            if (!_memoryCache.TryGetValue(cacheKey, out NewsApiResponseDTO? results))
            {
                results = await _newsRepository.GetTopHeadlines(topHeadlines, token);
                _memoryCache.Set(cacheKey, results, TimeSpan.FromMinutes(10));
            }
           
            return results ?? new NewsApiResponseDTO();
        }

        /// <summary>
        /// Генерирует уникальный ключ кэша на основе параметров запроса путем сериализации в JSON
        /// </summary>
        /// <param name="topHeadlines">Параметры фильтрации для получения главных новостей</param>
        /// <returns>Уникальная строка для использования в качестве ключа кэша</returns>
        private static string GenerateCacheKey(TopHeadlinesSourceDTO topHeadlines)
        {
            string json = System.Text.Json.JsonSerializer.Serialize(topHeadlines);
            return $"news_top_headlines_{json}";
        }
    }
}
