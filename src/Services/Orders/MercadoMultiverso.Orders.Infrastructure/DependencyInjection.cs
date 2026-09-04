using MercadoMultiverso.Orders.Application.Abstractions.Catalog;
using MercadoMultiverso.Orders.Application.Abstractions.Messaging;
using MercadoMultiverso.Orders.Application.Abstractions.Persistence;
using MercadoMultiverso.Orders.Infrastructure.Catalog;
using MercadoMultiverso.Orders.Infrastructure.Messaging.Kafka;
using MercadoMultiverso.Orders.Infrastructure.Persistence;
using MercadoMultiverso.Orders.Infrastructure.Persistence.Outbox;
using MercadoMultiverso.Orders.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MercadoMultiverso.Orders.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("OrdersDb")
            ?? throw new InvalidOperationException(
                "Orders database connection string is not configured.");

        var catalogBaseUrl =
            configuration["Services:Catalog:BaseUrl"]
            ?? throw new InvalidOperationException(
                "Catalog service URL is not configured.");

        services.AddDbContext<OrdersDbContext>(
            options =>
            {
                options.UseSqlServer(
                    connectionString);
            });

        services.AddScoped<
            IOrderRepository,
            OrderRepository>();

        services.AddScoped<
            IOutboxWriter,
            OutboxWriter>();

        services.AddSingleton<KafkaProducer>();

        services.AddHostedService<OutboxProcessor>();

        services.AddScoped<IUnitOfWork>(
            serviceProvider =>
                serviceProvider.GetRequiredService<OrdersDbContext>());

        services.AddHttpClient<
            ICatalogService,
            CatalogService>(
            client =>
            {
                client.BaseAddress =
                    new Uri(catalogBaseUrl);
            });

        return services;
    }
}