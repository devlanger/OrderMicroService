using RabbitMQ.Client;

namespace OrderMicroService.Infrastructure.Messaging;

public class RabbitMqPublisher : IEventPublisher
{
    private const string Hostname = "localhost";

    public async Task PublishAsync<TEvent>(string exchange, TEvent @event, CancellationToken cancellationToken = default) where TEvent : class
    {
        var factory = new ConnectionFactory() { HostName = Hostname };
        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync("order_exchange", ExchangeType.Fanout, cancellationToken: cancellationToken);

        var body = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(@event);
        await channel.BasicPublishAsync(exchange,  string.Empty, false, body, cancellationToken);
    }
}