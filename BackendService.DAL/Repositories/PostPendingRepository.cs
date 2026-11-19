using AutoMapper;
using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;

namespace BackendService.DAL.Repositories
{
    public class PostPendingRepository(ApplicationDbContext dbContext, IMapper mapper) : IPostPendingRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        private readonly IMapper _mapper = mapper;
        private const int BatchSize = 50;
        
		public async Task<List<PostPendingEditDTO>> GetPostsPendingNotPublishedBatch(CancellationToken token = default)
		{
			var query = _dbContext.PostsPending
                .AsNoTracking()
                .Where(c => c.MessageStatus == MessageStatusEnum.Pending)
                .OrderBy(c => c.Id)
                .Take(BatchSize);

			return await _mapper.ProjectTo<PostPendingEditDTO>(query).ToListAsync(token);
		}

		public async Task<PostPendingViewDTO?> GetPostPendingById(int postPendingId, CancellationToken token = default)
        {
            return await _mapper.ProjectTo<PostPendingViewDTO>(
                _dbContext.PostsPending.AsNoTracking()
            ).FirstOrDefaultAsync(c => c.Id == postPendingId, token);
        }

        public async Task<ModerationStatusEnum?> GetPostPendingStatus(int postPendingId, CancellationToken token = default)
        {
            return await _dbContext.PostsPending
                .AsNoTracking()
                .Where(c => c.Id == postPendingId)
                .Select(c => (ModerationStatusEnum?)c.Status).FirstOrDefaultAsync(token);
        }

        public async Task<Guid?> GetUserIdByPostPendingId(int postPendingId, CancellationToken token = default)
        {
            return await _dbContext.PostsPending
                .AsNoTracking()
                .Where(c => c.Id == postPendingId)
                .Select(c => (Guid?)c.UserId).FirstOrDefaultAsync(token);
        }

        public async Task<bool> DeletePostPending(int postPendingId, CancellationToken token = default)
        {
            var result = await _dbContext.PostsPending
                .Where(c => c.Id == postPendingId)
                .ExecuteDeleteAsync(token);

            return result != 0;
        }

        public async Task<PostPendingEditDTO?> SavePostPending(PostPendingEditDTO postPending, Guid userId, CancellationToken token = default)
        {
            PostPendingEntity? postPendingEntity;

            if (postPending.Id == 0)
            {
                postPendingEntity = _mapper.Map<PostPendingEntity>(postPending);
                postPendingEntity.UserId = userId;
                _dbContext.PostsPending.Add(postPendingEntity);
            }
            else
            {
                postPendingEntity = await _dbContext.PostsPending.FirstOrDefaultAsync(c => c.Id == postPending.Id, token);
                if (postPendingEntity is null) return null;

                _mapper.Map(postPending, postPendingEntity);
                postPendingEntity.Status = ModerationStatusEnum.Pending;
                postPendingEntity.RejectionReason = null;
            }

            await _dbContext.SaveChangesAsync(token);
            return _mapper.Map<PostPendingEditDTO>(postPendingEntity);
        }

        public async Task<bool> UpdateModerationResult(PostModeratedEvent postModeratedEvent, CancellationToken token = default)
        {
            var result = await _dbContext.PostsPending
                .Where(c => c.Id == postModeratedEvent.PendingId)
                .ExecuteUpdateAsync(c => c
                    .SetProperty(x => x.Status, postModeratedEvent.Status)
                    .SetProperty(x => x.RejectionReason, postModeratedEvent.RejectionReason), token);

            return result != 0;
        }        

        public async Task<HashSet<int>> UpdateStatusPublishedPosts(IReadOnlyCollection<int> postPendingIds, CancellationToken token = default)
        {
            var foundIds = await _dbContext.PostsPending
                .AsNoTracking()
                .Where(c => postPendingIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync(token);

            if (foundIds.Count > 0)
            {
                await _dbContext.PostsPending
                    .Where(c => foundIds.Contains(c.Id))
                    .ExecuteUpdateAsync(c => c
                        .SetProperty(x => x.MessageStatus, MessageStatusEnum.Sent), token);
            }

            return foundIds.ToHashSet();
		}

        public async Task IncrementRetryCount(int postPendingId, int maxRetries = 5, CancellationToken token = default)
        {
            await _dbContext.PostsPending
                .Where(c => c.Id == postPendingId)
                .ExecuteUpdateAsync(c => c
                    .SetProperty(x => x.RetryCount, x => x.RetryCount + 1)
                    .SetProperty(
                        x => x.MessageStatus, 
                        x => x.RetryCount + 1 >= maxRetries 
                            ? MessageStatusEnum.Failed 
                            : x.MessageStatus
                    ), token);
        }
    }
}
