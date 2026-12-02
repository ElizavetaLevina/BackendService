using AutoMapper;
using BackendService.BLL.Interfaces;
using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.DTO;

namespace BackendService.DAL.Repositories;

public class CommentRepository(ApplicationDbContext dbContext, IMapper mapper) : ICommentRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<bool> SaveComment(CommentEvent comment, CancellationToken token = default)
	{
		CommentEntity? commentEntity;

        if (comment.UpdatedAt is null)
        {
            commentEntity = _mapper.Map<CommentEntity>(comment);
            _dbContext.Add(commentEntity);
        }
        else
        {
            commentEntity = await _dbContext.Comments.FirstOrDefaultAsync(c => c.CommentId == comment.CommentId, token);
            if (commentEntity is null) return false;

            _mapper.Map(comment, commentEntity);
        }
        await _dbContext.SaveChangesAsync(token);
	    return true;
	}

	public async Task<bool> DeleteComment(int commentId, CancellationToken token = default)
	{
		var result = await _dbContext.Comments
            .Where(c => c.CommentId == commentId && c.IsDeleted == false)
            .ExecuteUpdateAsync(c => c
                .SetProperty(x => x.IsDeleted, true)
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow), token);

        return result != 0;
	}
}
