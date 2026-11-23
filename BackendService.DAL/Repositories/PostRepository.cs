using AutoMapper;
using BackendService.Common.DTO;
using BackendService.BLL.Interfaces;
using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendService.DAL.Repositories
{
    public class PostRepository(ApplicationDbContext dbContext, IMapper mapper) : IPostRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        private readonly IMapper _mapper = mapper;

        public async Task<PagedResult<PostDTO>> GetPosts(PageRequest pageRequest, CancellationToken token = default)
        {
            var query = _dbContext.Posts.AsNoTracking()
                .Where(c => c.Deleted == false)
                .OrderBy(p => p.Id)
                .Skip((pageRequest.Page - 1) * pageRequest.PageSize)
                .Take(pageRequest.PageSize);

            var result = new PagedResult<PostDTO>()
            {
                Items = await _mapper.ProjectTo<PostDTO>(query).ToListAsync(token),
                TotalCount = await _dbContext.Posts.AsNoTracking().Where(c => c.Deleted == false).CountAsync(token),
                Page = pageRequest.Page,
                PageSize = pageRequest.PageSize
            };

            return result;
        }

        public async Task<PostDTO?> GetPostById(int postId, CancellationToken token = default)
        {
            return await _mapper.ProjectTo<PostDTO>(
                _dbContext.Posts
                .AsNoTracking()
                .Where(c => c.Id == postId && c.Deleted == false))
                .FirstOrDefaultAsync(token);
        }

        public async Task<bool> DeletePost(int postId, CancellationToken token = default)
        {
            var result = await _dbContext.Posts
                .Where(c => c.Id == postId)
                .ExecuteUpdateAsync(c => c
                    .SetProperty(x => x.Deleted, true), token);

            return result != 0;
        }

        public async Task<bool> AddPost(PostEditDTO post, Guid userId, CancellationToken token = default)
        {
            PostEntity? postEntity;

            if (post.Id != 0)
            {
                postEntity = await _dbContext.Posts.Include(p => p.Tags).Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == post.Id, token);

				if (postEntity == null) return false;

                _mapper.Map(post, postEntity);
                postEntity.Tags = await _dbContext.Tags.Where(c => post.Tags.Contains(c.Id) && c.Deleted == false).ToListAsync(token);
                postEntity.Images = await _dbContext.Images.Where(c => post.Images.Contains(c.Id)).ToListAsync(token);
                postEntity.DateUpdate = DateTime.Now;
            }
            else
            {
                postEntity = _mapper.Map<PostEntity>(post);
                postEntity.DateCreate = DateTime.Now;
                postEntity.UserId = userId;
                postEntity.Tags = await _dbContext.Tags.Where(c => post.Tags.Contains(c.Id) && c.Deleted == false).ToListAsync(token);

                _dbContext.Posts.Add(postEntity);
            }
            await _dbContext.SaveChangesAsync(token);
			return true;
        }

        public async Task<Guid?> GetUserIdByPostId(int postId, CancellationToken token = default)
        {
            return await _dbContext.Posts
                .AsNoTracking()
                .Where(c => c.Id == postId)
                .Select(c => (Guid?)c.UserId)
                .FirstOrDefaultAsync(token);
        }

        public async Task<bool> PostExists(int postId, CancellationToken token = default)
        {
            return await _dbContext.Posts
                .AsNoTracking()
                .Where(c => c.Id == postId && c.Deleted == false)
                .AnyAsync(token);
        }
    }
}
