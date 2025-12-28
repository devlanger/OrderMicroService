namespace OrderMicroService.Application.Dtos;

public class OrderDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<OrderItemDto> OrderItems { get; set; } = [];
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string OrderStatus { get; set; }
}