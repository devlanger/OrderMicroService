using Microsoft.Extensions.DependencyInjection;
using OrderMicroService.Application.Interfaces;
using OrderMicroService.Application.Services;

namespace OrderMicroService.Application.Extensions;

public static class ApplicationCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}