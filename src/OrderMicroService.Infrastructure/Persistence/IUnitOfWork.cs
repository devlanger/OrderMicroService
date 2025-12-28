using OrderMicroService.Infrastructure.Persistence.Repositories;

namespace OrderMicroService.Infrastructure.Persistence;

public interface IUnitOfWork
{
    IOrderRepository OrderRepository { get; }
    IOutboxEventRepository OutboxEventRepository { get; }
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
}