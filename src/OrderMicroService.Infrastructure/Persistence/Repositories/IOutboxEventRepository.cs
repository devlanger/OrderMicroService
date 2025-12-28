namespace OrderMicroService.Infrastructure.Persistence.Repositories;

public interface IOutboxEventRepository
{ 
    Task<OutboxEvent> AddAsync(OutboxEvent outboxEvent);
    Task<OutboxEvent?> GetEventByOrderId(int orderId, CancellationToken cancellationToken);
    Task<List<OutboxEvent>> GetPendingEventsAsync(int maxEvents, CancellationToken cancellationToken);
}