using OrderMicroService.Application.Dtos;

public class CreateOrderRequest
{
    public int CustomerId { get; set; }
    public List<OrderItemDto> OrderItems { get; set; } = [];
}