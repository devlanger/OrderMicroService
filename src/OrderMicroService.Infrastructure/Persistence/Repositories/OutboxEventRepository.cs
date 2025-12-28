using Microsoft.EntityFrameworkCore;

namespace OrderMicroService.Infrastructure.Persistence.Repositories;

public class OutboxEventRepository(ApplicationDbContext dbContext) : IOutboxEventRepository
{
    public async Task<OutboxEvent> AddAsync(OutboxEvent outboxEvent)
    {
        await dbContext.OutboxEvents.AddAsync(outboxEvent);
        return outboxEvent;
    }

    public Task<OutboxEvent?> GetEventByOrderId(int orderId, CancellationToken cancellationToken)
    {
        //TODO: Implement in db
        return null;
    }

    public async Task<List<OutboxEvent>> GetPendingEventsAsync(int maxEvents, CancellationToken cancellationToken)
    {
        return await dbContext.OutboxEvents
            .Where(e => !e.Sent)
            .Take(maxEvents)
            .ToListAsync(cancellationToken);
    }
}