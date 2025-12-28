namespace OrderMicroService.Infrastructure.Persistence.Repositories;

public class OrderRepository(ApplicationDbContext dbContext) : IOrderRepository
{
    public async Task<Order> AddAsync(Order order)
    {
        await dbContext.Orders.AddAsync(order);
        return order;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await dbContext.Orders.FindAsync(id);
    }
}