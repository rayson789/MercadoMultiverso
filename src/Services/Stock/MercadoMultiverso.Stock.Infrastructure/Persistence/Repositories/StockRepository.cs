using MercadoMultiverso.Stock.Application.Abstractions.Persistence;
using MercadoMultiverso.Stock.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MercadoMultiverso.Stock.Infrastructure.Persistence.Repositories;

public sealed class StockRepository : IStockRepository
{
    private readonly StockDbContext _dbContext;

    public StockRepository(StockDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> TryReserveAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StockItems
            .Where(stock =>
                stock.ProductId == productId &&
                stock.AvailableQuantity >= quantity)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        stock => stock.AvailableQuantity,
                        stock => stock.AvailableQuantity - quantity)
                    .SetProperty(
                        stock => stock.ReservedQuantity,
                        stock => stock.ReservedQuantity + quantity),
                cancellationToken);
    }

    public async Task<int?> GetAvailableQuantityAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StockItems
            .Where(stock =>
                stock.ProductId == productId)
            .Select(stock =>
                (int?)stock.AvailableQuantity)
            .SingleOrDefaultAsync(
                cancellationToken);
    }
}