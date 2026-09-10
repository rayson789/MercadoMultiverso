using MercadoMultiverso.Stock.Application.Stocks.ReserveStock;
using Microsoft.Extensions.DependencyInjection;

namespace MercadoMultiverso.Stock.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ReserveStockHandler>();

        return services;
    }
}
