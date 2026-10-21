using BackendService.BLL.Interfaces;
using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendService.DAL.Repositories
{
	public class ProcessedMessageRepository(ApplicationDbContext dbContext) : IProcessedMessageRepository
	{
		private readonly ApplicationDbContext _dbContext = dbContext;
        
		public void AddMessage(Guid messageId)
		{
			var messageEntity = new ProcessedMessageEntity { MessageId = messageId };
			_dbContext.ProcessedMessages.Add(messageEntity);
		}

		public async Task<bool> HasMessage(Guid messageId, CancellationToken token = default)
		{
			var messageEntity = await _dbContext.ProcessedMessages.FirstOrDefaultAsync(c => c.MessageId == messageId, token);

			if (messageEntity == null) return false;
			else return true;
		}
        
        public async Task DeleteMessages(DateTime deleteBefore, CancellationToken token = default)
        {
	        await _dbContext.ProcessedMessages.Where(c => c.ProcessedAt < deleteBefore).ExecuteDeleteAsync(token);
        }
	}
}