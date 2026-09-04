using MercadoMultiverso.Orders.Application.Abstractions.Persistence;
using MercadoMultiverso.Orders.Domain.Orders;
using MercadoMultiverso.Orders.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace MercadoMultiverso.Orders.Infrastructure.Persistence;
public sealed class OrdersDbContext : DbContext, IUnitOfWork
{
    public OrdersDbContext(
        DbContextOptions<OrdersDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders =>
        Set<Order>();

    public DbSet<OrderItem> OrderItems =>
        Set<OrderItem>();

    public DbSet<OutboxMessage> OutboxMessages =>
        Set<OutboxMessage>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OrdersDbContext).Assembly);
    }
}