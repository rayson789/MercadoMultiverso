using MercadoMultiverso.Orders.Application.Orders.CreateOrder;
using Microsoft.Extensions.DependencyInjection;
namespace MercadoMultiverso.Orders.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateOrderHandler>();

        return services;
    }
}