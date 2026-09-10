using MercadoMultiverso.Stock.Application.Abstractions.Persistence;

namespace MercadoMultiverso.Stock.Application.Stocks.ReserveStock;

public sealed class ReserveStockHandler
{
    private readonly IStockRepository _stockRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReserveStockHandler(IStockRepository stockRepository, IUnitOfWork unitOfWork)
    {
        _stockRepository = stockRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReserveStockResult> HandleAsync(ReserveStockCommand command, CancellationToken cancellationToken = default)
    {
        if (command.OrderId == Guid.Empty)
        {
            throw new ArgumentException(
                "Order is required.",
                nameof(command));
        }

        if (command.Items.Count == 0)
        {
            throw new ArgumentException(
                "At least one stock item is required.",
                nameof(command));
        }

        if (command.Items.Any(item => item.Quantity <= 0))
        {
            throw new ArgumentException(
                "Stock quantity must be greater than zero.",
                nameof(command));
        }

        await using var transaction =
            await _unitOfWork.BeginTransactionAsync(
                cancellationToken);

        var failures =
            new List<StockReservationFailure>();

        foreach (var item in command.Items)
        {
            var affectedRows =
                await _stockRepository.TryReserveAsync(
                    item.ProductId,
                    item.Quantity,
                    cancellationToken);

            if (affectedRows == 1)
            {
                continue;
            }

            var availableQuantity =
                await _stockRepository.GetAvailableQuantityAsync(
                    item.ProductId,
                    cancellationToken)
                ?? 0;

            failures.Add(
                new StockReservationFailure(
                    item.ProductId,
                    item.Quantity,
                    availableQuantity));
        }

        if (failures.Count > 0)
        {
            await transaction.RollbackAsync(
                cancellationToken);

            return new ReserveStockResult(
                command.OrderId,
                false,
                failures);
        }

        await transaction.CommitAsync(
            cancellationToken);

        return new ReserveStockResult(
            command.OrderId,
            true,
            []);
    }
}