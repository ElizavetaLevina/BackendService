using BackendService.BLL.Interfaces;

namespace BackendService.BLL.Logics
{
	public class ProcessedMessageLogic(IProcessedMessageRepository messageRepository) : IProcessedMessageLogic
	{
		private readonly IProcessedMessageRepository _messageRepository = messageRepository;
        
		public void AddMessage(Guid messageId)
		{
			_messageRepository.AddMessage(messageId);
		}

		public async Task<bool> HasMessage(Guid messageId, CancellationToken token = default)
		{
			return await _messageRepository.HasMessage(messageId, token);
		}

		public async Task DeleteMessages(DateTime deleteBefore, CancellationToken token = default)
		{
			await _messageRepository.DeleteMessages(deleteBefore, token);
		}
	}
}