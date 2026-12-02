using BackendService.API.HostedServices;
using BackendService.API.Options;
using BackendService.API.Utils;
using BackendService.BLL.Interfaces;
using BackendService.BLL.Logics;
using BackendService.BLL.Options;
using BackendService.BLL.Validators;
using BackendService.DAL.Repositories;
using BackendService.DAL.UnitOfWork;
using DotNetEnv;
using FluentValidation;

namespace BackendService.API.Configurations
{
    /// <summary>
    /// Конфигурация бизнес-логики, репозиториев и внешних сервисов
    /// </summary>
    public static class ConfigureServicesLogic
    {
        /// <summary>
        /// Регистрирует репозитории, логику, HttpClient и обработчики исключений
        /// </summary>
        /// <param name="services">Коллекция сервисов</param>
        /// <param name="configuration">Конфигурация приложения</param>
        /// <exception cref="InvalidOperationException">Выбрасывается, если не установлены обязательные переменные окружения: API_KEY или BASE_API_URL</exception>
        public static void ConfigureServices(IServiceCollection services, ConfigurationManager configuration)
        {
            // Загружаем переменные из .env файла
            Env.Load();

            // Добавляем переменные окружения в конфигурацию
            configuration.AddEnvironmentVariables();

            // Обязательные переменные окружения для внешнего API
            var apiKey = Environment.GetEnvironmentVariable("API_KEY") ?? throw new InvalidOperationException("API_KEY не установлен");
            var baseUrl = Environment.GetEnvironmentVariable("BASE_API_URL") ?? throw new InvalidOperationException("BASE_API_URL не установлен");

            // HttpClient для NewsApi с User-Agent
            services.AddHttpClient("NewsApi", client =>
            {
                client.DefaultRequestHeaders.Add("User-Agent", "BackendService/1.0");
                client.Timeout = TimeSpan.FromSeconds(10); 
            });

            services.AddSingleton<INewsRepository>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var client = factory.CreateClient("NewsApi");
                return new NewsRepository(apiKey, baseUrl, client);
            });

            // Кэш
            services.AddMemoryCache();

            //Валидаторы
            services.AddValidatorsFromAssemblyContaining<TopHeadlinesSourceDTOValidator>();

            // Фоновые сервисы
            services.AddHostedService<PostPendingPublisherService>();
            services.AddHostedService<ProcessedMessagesCleanupService>();
            services.AddHostedService<ErrorQueueMonitorService>();
            services.AddHostedService<CommentConsumerService>();

            // Репозитории
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<IImageRepository, ImageRepository>();
            services.AddScoped<IPostPendingRepository, PostPendingRepository>();
            services.AddScoped<IProcessedMessageRepository, ProcessedMessageRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Бизнес-логика
            services.AddScoped<IPostLogic, PostLogic>();
            services.AddScoped<ITagLogic, TagLogic>();
            services.AddScoped<IImageLogic, ImageLogic>();
            services.AddScoped<IPostPendingLogic, PostPendingLogic>();
            services.AddScoped<IPostPendingPublisherLogic, PostPendingPublisherLogic>();
            services.AddScoped<IProcessedMessageLogic, ProcessedMessageLogic>();
            services.AddScoped<INewsLogic, NewsLogic>();
            services.AddScoped<ICommentConsumerLogic, CommentConsumerLogic>();
            services.AddScoped<ICommentPublisherDlqLogic, CommentPublisherDlqLogic>();

            // Options
            services.Configure<ProcessedMessagesCleanupOptions>(
	            configuration.GetSection(ProcessedMessagesCleanupOptions.SectionName));
            services.Configure<PostPendingPublisherOptions>(
	            configuration.GetSection(PostPendingPublisherOptions.SectionName));
            services.Configure<ErrorQueueMonitorOptions>(
	            configuration.GetSection(ErrorQueueMonitorOptions.SectionName));
            services.Configure<NewsOptions>(configuration.GetSection(NewsOptions.SectionName));
            services.Configure<CommentConsumerOptions>(
                configuration.GetSection(CommentConsumerOptions.SectionName));
            
			// Глобальная обработка исключений
			services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
        }
    }
}
