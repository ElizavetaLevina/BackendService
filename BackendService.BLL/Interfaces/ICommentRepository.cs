using Shared.Contracts.DTO;

namespace BackendService.BLL.Interfaces;

public interface ICommentRepository
{
    /// <summary>
    /// Сохранение комментария
    /// </summary>
    /// <param name="comment">Комменатрий для сохранения</param>
    /// <param name="token">Токен отмены</param>
    /// <returns>Сохранен ли комментарий</returns>
    Task<bool> SaveComment(CommentEvent comment, CancellationToken token = default);
    
    /// <summary>
    /// Удаление комментария
    /// </summary>
    /// <param name="commentId">Идентификатор комментария</param>
    /// <param name="token">Токен отмены</param>
    /// <returns>Удален ли комментарий</returns>
    Task<bool> DeleteComment(int commentId, CancellationToken token = default);
}