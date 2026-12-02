namespace BackendService.BLL.Interfaces
{
	public interface IPostPendingPublisherLogic
	{
		/// <summary>
		/// Отправка постов на модерацию и обновление их статусов
		/// </summary>
		/// <param name="token">Токен отмены</param>
		/// <returns>Количество отправленных на модерацию постов</returns>
		Task<int> PublishMessage(CancellationToken token = default);
	}
}
