namespace BackendService.BLL.Interfaces;

public interface ICommentConsumerLogic
{
    /// <summary>
    /// Обработка полученного комментария
    /// </summary>
    /// <param name="commentEvent">Комментарий</param>
    /// <param name="token">Токен отмены</param>
    /// <returns>Задача обработки</returns>
    Task ConsumeComment (string commentEvent, CancellationToken token = default);
}
