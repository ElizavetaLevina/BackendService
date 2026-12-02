using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using FluentValidation;
using MassTransit;
using Microsoft.Extensions.Caching.Memory;
using ValidationException = Shared.Contracts.Exceptions.ValidationException;
using BackendService.BLL.Extensions;
using Microsoft.Extensions.Options;
using BackendService.BLL.Options;
using System.Security.Cryptography;
using System.Text;

namespace BackendService.BLL.Logics
{
    public class NewsLogic(INewsRepository newsRepository, IMemoryCache memoryCache, IValidator<TopHeadlinesSourceDTO> validator, IOptions<NewsOptions> options) : INewsLogic
    {
        private readonly INewsRepository _newsRepository = newsRepository;
        private readonly IMemoryCache _memoryCache = memoryCache;
        private readonly IValidator<TopHeadlinesSourceDTO> _validator = validator;
        private readonly IOptions<NewsOptions> _options = options;

        public async Task<NewsApiResponseDTO> GetTopHeadlines(TopHeadlinesSourceDTO topHeadlines, CancellationToken token = default)
        {
            var result = await _validator.ValidateAsync(topHeadlines, token);
            if (!result.IsValid) throw new ValidationException(result.Errors.ToErrorDictionary());

            var cacheKey = GenerateCacheKey(topHeadlines);

            if (!_memoryCache.TryGetValue(cacheKey, out NewsApiResponseDTO? results))
            {
                results = await _newsRepository.GetTopHeadlines(topHeadlines, token);
                _memoryCache.Set(cacheKey, results, TimeSpan.FromMinutes(_options.Value.CacheLifetimeMinutes));
            }
           
            return results ?? new NewsApiResponseDTO();
        }

        /// <summary>
        /// Генерирует ключ кэша на основе параметров запроса: DTO сериализуется в JSON,
        /// затем вычисляется SHA256-хэш, который используется в качестве ключа
        /// </summary>
        /// <param name="topHeadlines">Параметры фильтрации для получения главных новостей</param>
        /// <returns>Уникальная строка для использования в качестве ключа кэша</returns>
        private static string GenerateCacheKey(TopHeadlinesSourceDTO topHeadlines)
        {
            string json = System.Text.Json.JsonSerializer.Serialize(topHeadlines);
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
            return $"news_top_headlines_{Convert.ToHexString(hash)[..16]}";
        }
    }
}
