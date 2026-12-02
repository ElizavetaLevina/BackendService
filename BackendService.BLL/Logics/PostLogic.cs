using BackendService.BLL.Extensions;
using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using FluentValidation;
using Shared.Contracts.Exceptions;
using ValidationException = Shared.Contracts.Exceptions.ValidationException;

namespace BackendService.BLL.Logics
{
    public class PostLogic(IPostRepository postRepository, IValidator<PageRequest> validator) : IPostLogic
    {
        private readonly IPostRepository _postRepository = postRepository;
        private readonly IValidator<PageRequest> _validator = validator;

        public async Task<PagedResult<PostDTO>> GetPosts(PageRequest pageRequest, CancellationToken token = default)
        {
            var result = await _validator.ValidateAsync(pageRequest, token);
            if (!result.IsValid) throw new ValidationException(result.Errors.ToErrorDictionary());

            return await _postRepository.GetPosts(pageRequest, token);
        }

        public async Task<PostDTO> GetPostById(int postId, CancellationToken token = default)
        {
            if (postId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

            var post = await _postRepository.GetPostById(postId, token);

            return post is null ? throw new NotFoundException($"Пост с ID {postId} не найден") : post;
        }

        public async Task DeletePost(int postId, Guid userId, CancellationToken token = default)
        {
            if (postId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

            if (await IsPostOwner(postId, userId, token) == false) throw new ForbiddenException("Недостаточно прав для удаления поста");

			var deleted = await _postRepository.DeletePost(postId, token);

			if (deleted == false) throw new NotFoundException($"Пост с ID {postId} не найден и не может быть удалён");
        }

        /// <summary>
        /// Проверяет, является ли указанный пользователь владельцем поста
        /// </summary>
        /// <param name="postId">Идентификатор поста</param>
        /// <param name="userId">Идентификатор пользователя для проверки</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат проверки</returns>
        private async Task<bool> IsPostOwner(int postId, Guid userId, CancellationToken token = default)
        {
            var userIdInPost = await _postRepository.GetUserIdByPostId(postId, token);
            return userIdInPost is null ? throw new NotFoundException($"Пост с ID {postId} не найден") : userId == userIdInPost;
        }
    }
}
