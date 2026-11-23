namespace BackendService.BLL.Options;

/// <summary>
/// Настройки кэширования новостей
/// </summary>
public class NewsOptions
{
    /// <summary>
    /// Имя секции в appsettings.json
    /// </summary>
    public const string SectionName = "News";

    /// <summary>
    /// Время хранения ответа в кэше минутах
    /// </summary>
    public int CacheLifetimeMinutes { get; set; } = 10;
}
