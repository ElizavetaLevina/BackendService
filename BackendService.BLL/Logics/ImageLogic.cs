using BackendService.BLL.Helpers;
using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Exceptions;

namespace BackendService.BLL.Logics
{
    public class ImageLogic(IImageRepository imageRepository, IPostRepository postRepository) : IImageLogic
    {
        readonly IImageRepository _imageRepository = imageRepository;
        readonly IPostRepository _postRepository = postRepository;

        public async Task<List<ImageViewDTO>> GetPostImages(int postId, CancellationToken token = default)
        {
            if (postId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

            if (await _postRepository.PostExists(postId, token) == false) 
                throw new NotFoundException($"Пост с ID {postId} не найден");

            return await _imageRepository.GetPostImages(postId, token);
        }

        public async Task DeleteImage(int imageId, Guid userId, CancellationToken token = default)
        {
            if (imageId <= 0) throw new ValidationException("ID должен быть положительным целым числом");

            var postId = await _imageRepository.GetPostIdByImageId(imageId, token) ?? throw new NotFoundException($"Картинка с ID {imageId} не найдена и не может быть удалена");

            if (await IsPostOwner(postId, userId, token) == false) throw new ForbiddenException("Недостаточно прав для удаления картинки");

            await _imageRepository.DeleteImage(imageId, token);
        }

        public async Task<int> SaveImage(IFormFile image, int postId, Guid userId, CancellationToken token = default)
        {
            if (await IsPostOwner(postId, userId, token) == false) throw new ForbiddenException("Недостаточно прав для добавления картинки");

            if (image is null || image.Length == 0) throw new ValidationException("Файл не выбран");

            if (image.Length > 10 * 1024 * 1024) throw new ValidationException("Файл не должен превышать 10MB");

            byte[] data; 

            using (var memoryStream = new MemoryStream())
            {
                await image.CopyToAsync(memoryStream, token);
                data = memoryStream.ToArray();
            }

            if (!ImageSignatureHelper.IsImage(data)) throw new ValidationException("Загружаемый файл должен быть изображением");

            try
            {
                return await _imageRepository.SaveImage(data, postId, token);
            }
            catch (DbUpdateException)
            {
                throw new NotFoundException($"Пост с ID {postId} не найден");
            }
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
