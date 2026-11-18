using BackendService.API.Filters;
using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BackendService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController(IPostLogic postLogic, IImageLogic imageLogic, IPostPendingLogic postPendingLogic) : ControllerBase
    {
        private readonly IPostLogic _postLogic = postLogic;
        private readonly IImageLogic _imageLogic = imageLogic;
        private readonly IPostPendingLogic _postPendingLogic = postPendingLogic;

        /// <summary>
        /// Получение списка постов
        /// </summary>
        /// <param name="page">номер страницы (начиная с 1)</param>
        /// <param name="pageSize">размер страницы</param>
        /// <param name="token">токен отмены</param>
        /// <returns>список постов</returns>
        [SwaggerOperation(Summary = "Получение списка постов", Description = "Возвращает страницу постов из базы данных")]
        [SwaggerResponse(200, "Успешный ответ", typeof(PagedResult<PostDTO>))]
        [SwaggerResponse(400, "Неверные параметры пагинации")]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserRead")]
        [HttpGet("list")]
        public async Task<ActionResult<PagedResult<PostDTO>>> GetPosts([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken token = default)
        {
            return Ok(await _postLogic.GetPosts(page, pageSize, token));
        }

        /// <summary>
        /// Получение поста по идентификатору
        /// </summary>
        /// <param name="postId">идентификатор поста</param>
        /// <param name="token">токен отмены</param>
        /// <returns>пост</returns>
        [SwaggerOperation(Summary = "Получение поста", Description = "Возвращает пост по его идентификатору из базы данных")]
        [SwaggerResponse(400, "Неверный формат ID (отрицательное или нулевое значение)")]
        [SwaggerResponse(404, "Пост с указанным ID не найден")]
        [SwaggerResponse(200, "Успешный ответ", typeof(PostDTO))]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserRead")]
        [HttpGet("{postId}")]
        public async Task<ActionResult<PostDTO>> GetPostById(int postId, CancellationToken token = default)
        {
            return Ok(await _postLogic.GetPostById(postId, token));
        }

        /// <summary>
        /// Удаление поста
        /// </summary>
        /// <param name="postId">идентификатор поста</param>
        /// <param name="token">токен отмены</param>
        /// <returns>пустой ответ со статусом 204 в случае успеха</returns>
        [SwaggerOperation(Summary = "Удаление поста", Description = "Удаляет пост по его идентификатору из базы данных")]
        [SwaggerResponse(204, "Пост успешно удалён")]
        [SwaggerResponse(400, "Неверный формат ID (отрицательное или нулевое значение)")]
        [SwaggerResponse(404, "Пост с указанным ID не найден")]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserEdit")]
        [UserIdFilter]
        [HttpDelete("{postId}")]
        public async Task<ActionResult> DeletePost(int postId, CancellationToken token = default)
        {
            var userId = (Guid)HttpContext.Items["UserId"]!;
            await _postLogic.DeletePost(postId, userId, token);
            return NoContent();
        }

        /// <summary>
        /// Создание поста
        /// </summary>
        /// <param name="post">пост</param>
        /// <param name="token">токен отмены</param>
        /// <returns>созданный пост</returns>
        [SwaggerOperation(Summary = "Создание поста", Description = "Создаёт пост")]
        [SwaggerResponse(201, "Пост успешно создан", typeof(PostPendingEditDTO))]
        [SwaggerResponse(400, "Неверные данные поста")]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserEdit")]
        [UserIdFilter]
        [HttpPost]
        public async Task<ActionResult<PostPendingEditDTO>> CreatePost(PostPendingEditDTO post, CancellationToken token = default)
        {
            var userId = (Guid)HttpContext.Items["UserId"]!;
            return StatusCode(StatusCodes.Status201Created, await _postPendingLogic.SavePostPending(post, userId, token));
        }

        /// <summary>
        /// Обновление поста
        /// </summary>
        /// <param name="post">пост</param>
        /// <param name="token">токен отмены</param>
        /// <returns>обновлённый пост</returns>
        [SwaggerOperation(Summary = "Редактирование поста", Description = "Редактирует пост по его идентификатору в базе данных")]
        [SwaggerResponse(200, "Успешный ответ", typeof(PostPendingEditDTO))]
        [SwaggerResponse(400, "Неверный формат ID (отрицательное или нулевое значение)")]
        [SwaggerResponse(404, "Пост с указанным ID не найден")]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserEdit")]
        [UserIdFilter]
        [HttpPut]
        public async Task<ActionResult<PostPendingEditDTO>> UpdatePost(PostPendingEditDTO post, CancellationToken token = default)
        {
            var userId = (Guid)HttpContext.Items["UserId"]!;
            return Ok(await _postPendingLogic.SavePostPending(post, userId, token));
        }

        /// <summary>
        /// Получение списка картинок для поста
        /// </summary>
        /// <param name="postId">id поста</param>
        /// <param name="token">токен отмены</param>
        /// <returns>список с данными картинок</returns>
        [SwaggerOperation(Summary = "Получение списка картинок для поста", Description = "Возвращает список картинок для поста по его идентификатору из базы данных")]
        [SwaggerResponse(200, "Успешный ответ", typeof(IReadOnlyList<ImageViewDTO>))]
        [SwaggerResponse(400, "Неверный формат ID (отрицательное или нулевое значение)")]
        [SwaggerResponse(404, "Пост с указанным ID не найден")]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserRead")]
        [HttpGet("images/list")]
        public async Task<ActionResult<IReadOnlyList<ImageViewDTO>>> GetPostImages([FromQuery] int postId, CancellationToken token = default)
        {
            var images = await _imageLogic.GetPostImages(postId, token);

            return Ok(images);
        }

        /// <summary>
        /// Удаление картинки
        /// </summary>
        /// <param name="imageId">идентификатор картинки</param>
        /// <param name="token">токен отмены</param>
        /// <returns>пустой ответ со статусом 204 в случае успеха</returns>
        [SwaggerOperation(Summary = "Удаление картинки", Description = "Удаляет картинку по её идентификатору из базы данных")]
        [SwaggerResponse(204, "Картинка успешно удалена")]
        [SwaggerResponse(400, "Неверный формат ID (отрицательное или нулевое значение)")]
        [SwaggerResponse(404, "Картинка с указанным ID не найдена")]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserEdit")]
        [UserIdFilter]
        [HttpDelete("image/{imageId}")]
        public async Task<ActionResult> DeleteImage(int imageId, CancellationToken token = default)
        {
            var userId = (Guid)HttpContext.Items["UserId"]!;
            await _imageLogic.DeleteImage(imageId, userId, token);
            return NoContent();
        }

        /// <summary>
        /// Загрузка картинки
        /// </summary>
        /// <param name="image">картинка для загрузки</param>
        /// <param name="postId">идентификатор поста</param>
        /// <param name="token">токен отмены</param>
        /// <returns>загруженная картинка</returns>
        [SwaggerOperation(Summary = "Загрузка картинки", Description = "Загружает картинку для поста в базу данных")]
        [SwaggerResponse(200, "Картинка успешно загружена", typeof(int))]
        [SwaggerResponse(400, "Неверные данные")]
        [SwaggerResponse(500, "Внутренняя ошибка сервера")]
        [Authorize(Policy = "UserEdit")]
        [UserIdFilter]
        [HttpPost("image")]
        public async Task<ActionResult<int>> CreateImage(IFormFile image,[FromQuery] int postId, CancellationToken token = default)
        {
            var userId = (Guid)HttpContext.Items["UserId"]!;
            var result = await _imageLogic.SaveImage(image, postId, userId, token);
            return Ok(result);
        }
    }
}
