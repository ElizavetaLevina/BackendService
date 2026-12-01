namespace BackendService.BLL.Interfaces;

public interface ICommentPublisherDlqLogic
{
    /// <summary>
	/// Отправка комментариев в dlq
	/// </summary>
    /// <param name="key">Ключ сообщение</param>
    /// <param name="value">Сообщение</param>
    /// <param name="topic">Название топика</param>
	/// <param name="token">Токен отмены</param>
	/// <returns>Отправлено ли сообщение</returns>
    Task<bool> PublishCommentDlq(string? key, string value, string topic, CancellationToken token = default);
}