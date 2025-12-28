using OrderMicroService.Infrastructure.Persistence.Repositories;

namespace OrderMicroService.Infrastructure.Persistence;

public class UnitOfWork(ApplicationDbContext dbContext, IOrderRepository orderRepositoryRepository, IOutboxEventRepository outboxEventRepository) : IUnitOfWork
{
    public IOrderRepository OrderRepository { get; } = orderRepositoryRepository;
    public IOutboxEventRepository OutboxEventRepository { get; } = outboxEventRepository;

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}
