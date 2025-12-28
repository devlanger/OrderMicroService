namespace OrderMicroService.Infrastructure.Messaging;

public interface IEventPublisher
{ 
    Task PublishAsync<TEvent>(string exchange, TEvent @event, CancellationToken cancellationToken = default) where TEvent : class;
}