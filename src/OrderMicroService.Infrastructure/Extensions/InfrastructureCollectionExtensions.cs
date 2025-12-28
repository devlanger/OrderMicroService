using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderMicroService.Infrastructure.Messaging;
using OrderMicroService.Infrastructure.Persistence;
using OrderMicroService.Infrastructure.Persistence.Repositories;
using OrderMicroService.Infrastructure.Workers;

namespace OrderMicroService.Infrastructure.Extensions;

public static class InfrastructureCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("LocalDb")));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOutboxEventRepository, OutboxEventRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IEventPublisher, RabbitMqPublisher>();
        services.AddHostedService<OutboxWorker>();
        
        return services;
    }
}