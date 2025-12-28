using OrderMicroService.Application.Dtos;
using OrderMicroService.Application.Interfaces;
using OrderMicroService.Application.Mappers;
using OrderMicroService.Infrastructure.Persistence;

namespace OrderMicroService.Application.Services;

public class OrderService(IUnitOfWork unitOfWork) : IOrderService
{
    public async Task<Order> CreateOrderAsync(OrderDto orderDto, CancellationToken cancellationToken = default)
    {
        var newOrder = OrderMapper.Map(orderDto);
        await unitOfWork.OrderRepository.AddAsync(newOrder);

        var outboxEvent = new OutboxEvent()
        {
            EventType = EventTypes.OrderCreated,
            Payload = System.Text.Json.JsonSerializer.Serialize(newOrder),
            CreatedAt = DateTime.UtcNow
        };
        
        await unitOfWork.OutboxEventRepository.AddAsync(outboxEvent);
        await unitOfWork.CommitAsync(cancellationToken);

        return newOrder;
    }

    public async Task<Order?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.OrderRepository.GetByIdAsync(orderId);

        if (order == null)
            return null;
        
        var outboxEvent = await unitOfWork.OutboxEventRepository.GetEventByOrderId(order.Id, cancellationToken);
        if (outboxEvent.Sent)
        {
            //TODO: set status of order
        }
        
        return order;
    }
}