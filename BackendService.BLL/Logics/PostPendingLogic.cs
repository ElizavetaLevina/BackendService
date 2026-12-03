using AutoMapper;
using BackendService.BLL.Extensions;
using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using FluentValidation;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;
using Shared.Contracts.Exceptions;
using ValidationException = Shared.Contracts.Exceptions.ValidationException;

namespace BackendService.BLL.Logics
{
    public class PostPendingLogic(IPostPendingRepository postPendingRepository, IPostRepository postRepository, IValidator<PostPendingEditDTO> validator, IMapper mapper) : IPostPendingLogic
    {
        private readonly IPostPendingRepository _postPendingRepository = postPendingRepository;
        private readonly IPostRepository _postRepository = postRepository;
        private readonly IValidator<PostPendingEditDTO> _validator = validator;
        private readonly IMapper _mapper = mapper;

        public async Task<PostPendingEditDTO> SavePostPending(PostPendingEditDTO postPending, Guid userId, CancellationToken token = default)
        {
            var validationResult = await _validator.ValidateAsync(postPending, token);
            if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors.ToErrorDictionary());

            await EnsureCanSavePending(postPending.Id, postPending.PostId, userId, token); 

			var result = await _postPendingRepository.SavePostPending(postPending, userId, token);
			return result ?? throw new NotFoundException($"Пост с ID {postPending.Id} не найден и не может быть отредактирован");
		}

        public async Task<bool> TryApprovePost(int postPendingId, Guid? correlationId,CancellationToken token = default)
        {
			var postPending = await GetPostPendingById(postPendingId, token);
            
            if (postPending == null) return false;

            if (correlationId is not null && postPending.MessageId != correlationId)
                return false;
            
			var post = _mapper.Map<PostEditDTO>(postPending);
			var added = await _postRepository.AddPost(post, postPending.UserId, token);

			if (added == false) return false;

			await DeletePostPending(postPending.Id, correlationId.Value, token);
			return true;
        }

        public async Task<bool> TryRejectPost(PostModeratedEvent postModeratedEvent, Guid? correlationId, CancellationToken token = default)
        {
            if (correlationId == null) return false;
            
            return await _postPendingRepository.UpdateModerationResult(postModeratedEvent, correlationId.Value, token);
        }

		/// <summary>
		/// Получение поста на модерации по идентификатору
		/// </summary>
		/// <param name="postPendingId">Идентификатор поста на модерации</param>
		/// <param name="token">Токен отмены</param>
		/// <returns>Пост</returns>
		private async Task<PostPendingViewDTO?> GetPostPendingById(int postPendingId, CancellationToken token = default)
		{
			if (postPendingId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

			var postPending = await _postPendingRepository.GetPostPendingById(postPendingId, token);

			return postPending;
		}

		/// <summary>
		/// Удаления поста
		/// </summary>
		/// <param name="postPendingId">Идентификатор поста для удаления</param>
        /// <param name="correlationId">Идентификатор исходного сообщения</param>
		/// <param name="token">Токен отмены</param>
		/// <returns>Задача удаления</returns>
		private async Task DeletePostPending(int postPendingId, Guid correlationId, CancellationToken token = default)
		{
			if (postPendingId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

			var deleted = await _postPendingRepository.DeletePostPending(postPendingId, correlationId,token);

			if (deleted == false) throw new NotFoundException($"Пост с ID {postPendingId} не найден и не может быть удалён");
		}

        /// <summary>
        /// Проверяет, можно ли сохранить пост: он должен существовать, не находиться на модерации и принадлежать пользователю.
        /// При нарушении любого из условий выбрасывает исключение
        /// </summary>
        /// <param name="postPendingId">Идентификатор поста на модерации</param>
        /// <param name="postId">Идентификатор опубликованного поста (null — если это новый пост)</param>
        /// <param name="userId">Идентификатор пользователя для проверки прав</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Задача проверки</returns>
        /// <exception cref="NotFoundException">Выбрасывается, если не найден пост</exception>
        /// <exception cref="ValidationException">Выбрасывается, если пост уже находится на модерации</exception>
        /// <exception cref="ForbiddenException">Выбрасывается, если пользователь не является автором поста</exception>
        private async Task EnsureCanSavePending(int postPendingId, int? postId, Guid userId, CancellationToken token = default)
        {
            if (postPendingId > 0)
            {
                var pending = await _postPendingRepository.GetPostPendingById(postPendingId, token)
                    ?? throw new NotFoundException($"Пост с ID {postPendingId} не найден");

                if (pending.Status == ModerationStatusEnum.Pending && pending.MessageStatus != MessageStatusEnum.Failed)
                    throw new ValidationException($"Пост с ID {postPendingId} находится на модерации, его нельзя отредактировать");

                if (pending.UserId != userId)
                    throw new ForbiddenException("Недостаточно прав для редактирования поста");

                if (pending.PostId != postId)
                    throw new ValidationException("Нельзя изменить PostId существующего поста на модерации");
            }
            else if (postId is not null)
            {
                var ownerId = await _postRepository.GetUserIdByPostId((int)postId, token)
                    ?? throw new NotFoundException($"Пост с ID {postId} не найден");

                if (ownerId != userId)
                    throw new ForbiddenException("Недостаточно прав для редактирования поста");
            }
        }
    }
}