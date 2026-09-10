using MercadoMultiverso.Stock.Domain.Stocks;

namespace MercadoMultiverso.Stock.Application.Abstractions.Persistence;

public interface IStockRepository
{
    Task<int> TryReserveAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);

    Task<int?> GetAvailableQuantityAsync(Guid productId, CancellationToken cancellationToken = default);
}