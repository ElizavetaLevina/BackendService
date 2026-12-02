using BackendService.Common.DTO;

namespace BackendService.BLL.Interfaces;

public interface ICommentPublisherDlqLogic
{
    /// <summary>
	/// Отправка комментариев в dlq
	/// </summary>
    /// <param name="dlqMessageInfo">Информация о сообщени</param>
	/// <param name="token">Токен отмены</param>
	/// <returns>Отправлено ли сообщение</returns>
    Task<bool> PublishCommentDlq(DlqMessageInfoDTO dlqMessageInfo, CancellationToken token = default);
}