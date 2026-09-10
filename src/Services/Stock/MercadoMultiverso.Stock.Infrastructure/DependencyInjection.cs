using MercadoMultiverso.Stock.Application.Abstractions.Persistence;
using MercadoMultiverso.Stock.Infrastructure.Messaging.kafka;
using MercadoMultiverso.Stock.Infrastructure.Persistence.Context;
using MercadoMultiverso.Stock.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MercadoMultiverso.Stock.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("StockDb")
            ?? throw new InvalidOperationException(
                "Stock database connection string is not configured.");

        services.AddDbContext<StockDbContext>(
            options =>
            {
                options.UseSqlServer(
                    connectionString);
            });

        services.AddScoped<IStockRepository, StockRepository>();

        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<StockDbContext>());

        services.AddHostedService<OrderCreatedConsumer>();

        return services;
    }
}
