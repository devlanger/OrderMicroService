using OrderMicroService.Application.Dtos;
using OrderMicroService.Domain.Entities;

namespace OrderMicroService.Application.Mappers;

public class OrderMapper
{
    public static OrderDto Map(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            CreatedAt = order.CreatedAt,
            TotalAmount = order.TotalAmount,
            OrderItems = order.OrderItems.Select(oi => new OrderItemDto
            {
                ProductId = oi.ProductId,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList(),
        };
    }
    
    public static Order Map(OrderDto orderDto)
    {
        return new Order
        {
            Id = orderDto.Id,
            CustomerId = orderDto.CustomerId,
            CreatedAt = DateTime.UtcNow,
            OrderItems = orderDto.OrderItems.Select(i => new OrderItem()
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList(),
            TotalAmount = orderDto.OrderItems.Sum(i => i.Quantity * i.UnitPrice)
        };
    }

    public static OrderDto Map(CreateOrderRequest orderRequest)
    {
        return new OrderDto
        {
            CustomerId = orderRequest.CustomerId,
            CreatedAt = DateTime.UtcNow,
            OrderItems = orderRequest.OrderItems.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList(),
            TotalAmount = orderRequest.OrderItems.Sum(i => i.Quantity * i.UnitPrice),
        };
    }
}