using BackendService.BLL.Interfaces;
using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendService.DAL.Repositories
{
	public class ProcessedMessageRepository(ApplicationDbContext dbContext) : IProcessedMessageRepository
	{
		private readonly ApplicationDbContext _dbContext = dbContext;
        
		public async Task AddMessage(Guid messageId, CancellationToken token = default)
		{
			var messageEntity = new ProcessedMessageEntity { MessageId = messageId };
			_dbContext.ProcessedMessages.Add(messageEntity);
			await _dbContext.SaveChangesAsync(token);
		}

		public async Task<bool> HasMessage(Guid messageId, CancellationToken token = default)
		{
			return await _dbContext.ProcessedMessages.AnyAsync(c => c.MessageId == messageId, token);
		}
        
        public async Task DeleteMessages(DateTime deleteBefore, CancellationToken token = default)
        {
	        await _dbContext.ProcessedMessages.Where(c => c.ProcessedAt < deleteBefore).ExecuteDeleteAsync(token);
        }
	}
}