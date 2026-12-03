using AutoMapper;
using BackendService.BLL.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.DTO;
using System.Collections.Concurrent;

namespace BackendService.BLL.Logics
{
	public class PostPendingPublisherLogic(IPostPendingRepository postPendingRepository, IPublishEndpoint publishEndpoint, IUnitOfWork unitOfWork, ILogger<IPostPendingPublisherLogic> logger, IMapper mapper) : IPostPendingPublisherLogic
	{
		private readonly IPostPendingRepository _postPendingRepository = postPendingRepository;
		private readonly IPublishEndpoint _publishEndpoint = publishEndpoint;
		private readonly IUnitOfWork _unitOfWork = unitOfWork;
		private readonly ILogger<IPostPendingPublisherLogic> _logger = logger;
		private readonly IMapper _mapper = mapper;

		public async Task<int> PublishMessage(CancellationToken token = default)
		{
			var posts = await _postPendingRepository.GetPostsPendingNotPublishedBatch(token);
			var publishedIds = new ConcurrentBag<int>();
			var failedIds = new ConcurrentBag<int>();

			var parallelOptions = new ParallelOptions() { MaxDegreeOfParallelism = 10, CancellationToken = token };

			await Parallel.ForEachAsync(posts, parallelOptions, async (post, parallelToken) =>
			{
				try
				{
                    await _publishEndpoint.Publish(
						_mapper.Map<PostSubmittedForModeration>(post), 
						context => context.MessageId = post.MessageId, 
						parallelToken);
						
					publishedIds.Add(post.Id);
				}
				catch (Exception ex)
				{
                    failedIds.Add(post.Id);
					_logger.LogError(ex, "Не удалось отправить на модерацию пост {PostId}", post.Id);
				}
			});
            
			await _unitOfWork.ExecuteInTransactionAsync(async() =>
			{
				foreach (var postId in failedIds)
				{
					await _postPendingRepository.IncrementRetryCount(postId, token: token);
				}

				if (!publishedIds.IsEmpty)
				{
					var updatedIds = await _postPendingRepository.UpdateStatusPublishedPosts(publishedIds, token);
					
					foreach (var postId in publishedIds)
					{
						if (!updatedIds.Contains(postId))
							_logger.LogWarning("Пост {PostId} не найден при обновлении статуса", postId);
					}
				}
			}, token);
			
			return publishedIds.Count;
		}
	}
}
