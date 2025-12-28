using OrderMicroService.Domain.Entities;

public class Order : BaseEntity
{
    public int CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}