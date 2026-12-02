using BackendService.BLL.Interfaces;
using BackendService.DAL.Models;

namespace BackendService.DAL.UnitOfWork
{
    public sealed class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext = dbContext;

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken token = default)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(token);
            await action();
            await transaction.CommitAsync(token);
        }

        public void Dispose() => _dbContext.Dispose();
    }
}
