using OrderMicroService.Application.Dtos;

namespace OrderMicroService.Application.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(OrderDto orderDto, CancellationToken cancellationToken = default);
    Task<Order?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default);
}