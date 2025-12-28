using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderMicroService.Infrastructure.Messaging;
using OrderMicroService.Infrastructure.Persistence;

namespace OrderMicroService.Infrastructure.Workers;

public class OutboxWorker(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await using var scope = serviceScopeFactory.CreateAsyncScope();
            var eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            
            var events = await unitOfWork.OutboxEventRepository.GetPendingEventsAsync(50, cancellationToken);
            foreach (var evt  in events)
            {
                await eventPublisher.PublishAsync("order_exchange", evt, cancellationToken);
                evt.Sent = true;
            }

            await unitOfWork.CommitAsync(cancellationToken);
            await Task.Delay(10000, cancellationToken);
        }
    }
}