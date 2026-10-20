namespace BackendService.BLL.Interfaces
{
	public interface IProcessedMessageRepository
	{
        /// <summary>
        /// Сохранение сообщения
        /// </summary>
        /// <param name="messageId">Идентификатор сообщения</param>
		void AddMessage(Guid messageId);

        /// <summary>
        /// Проверка, обработано ли сообщение
        /// </summary>
        /// <param name="messageId">Идентификатор сообщения</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат проверки</returns>
		Task<bool> HasMessage(Guid messageId, CancellationToken token = default);
	}
}