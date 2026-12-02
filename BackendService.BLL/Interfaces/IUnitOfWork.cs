namespace BackendService.BLL.Interfaces
{
    /// <summary>
    /// Unit of Work для управления транзакциями
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Сохраняет все изменения одной транзакцией
        /// </summary>
        /// <param name="action">Работа с репозиториями</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Задача транзакции</returns>
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken token = default);
    }
}
