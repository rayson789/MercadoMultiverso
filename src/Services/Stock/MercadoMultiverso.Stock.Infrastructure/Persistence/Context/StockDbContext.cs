using MercadoMultiverso.Stock.Application.Abstractions.Persistence;
using MercadoMultiverso.Stock.Domain.Stocks;
using MercadoMultiverso.Stock.Infrastructure.Persistence.Transactions;
using Microsoft.EntityFrameworkCore;

namespace MercadoMultiverso.Stock.Infrastructure.Persistence.Context;

public sealed class StockDbContext : DbContext, IUnitOfWork
{
    public StockDbContext(DbContextOptions<StockDbContext> options) : base(options)
    {
    }

    public DbSet<StockItem> StockItems =>
        Set<StockItem>();

    public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction =
            await Database.BeginTransactionAsync(cancellationToken);

        return new EfTransaction(
            transaction);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StockDbContext).Assembly);
    }
}