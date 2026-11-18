using AutoMapper;
using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendService.DAL.Repositories
{
    public class TagRepository(ApplicationDbContext dbContext, IMapper mapper) : ITagRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        private readonly IMapper _mapper = mapper;

        public async Task<PagedResult<TagEditDTO>> GetTags(int page, int pageSize, CancellationToken token = default)
        {
            var query = _dbContext
                .Tags.AsNoTracking()
                .Where(c => !c.Deleted)
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var result = new PagedResult<TagEditDTO>()
            {
                Items =  await _mapper.ProjectTo<TagEditDTO>(query).ToListAsync(token),
                TotalCount = await _dbContext.Tags.AsNoTracking().Where(c => c.Deleted == false).CountAsync(token),
                Page = page,
                PageSize = pageSize
            };

            return result;
        }

        public async Task<TagEditDTO?> GetTagById(int tagId, CancellationToken token = default)
        {
            return await _mapper.ProjectTo<TagEditDTO>(
                _dbContext.Tags
                .AsNoTracking()
                .Where(c => c.Id == tagId && c.Deleted == false))
                .FirstOrDefaultAsync(token);
        }

        public async Task<bool> DeleteTag(int tagId, CancellationToken token = default)
        {
            var postEntity = await _dbContext.Tags.Include(p => p.Posts).FirstOrDefaultAsync(p => p.Id == tagId, token);

            if (postEntity == null)
                return false;

            postEntity.Posts.Clear();
            postEntity.Deleted = true;
            await _dbContext.SaveChangesAsync(token);
            return true;
        }

        public async Task<TagEditDTO?> SaveTag(TagEditDTO tag, CancellationToken token = default)
        {
            TagEntity? tagEntity;

            if (tag.Id != 0)
            {
                tagEntity = await _dbContext.Tags.FirstOrDefaultAsync(c => c.Id == tag.Id, token);

                if (tagEntity == null)
                    return null;

                _mapper.Map(tag, tagEntity);
            }
            else
            {
                tagEntity = _mapper.Map<TagEntity>(tag);
                _dbContext.Tags.Add(tagEntity);
            }

            await _dbContext.SaveChangesAsync(token);
            return _mapper.Map<TagEditDTO>(tagEntity);
        }
    }
}
