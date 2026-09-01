using MercadoMultiverso.Orders.Domain.Orders;

namespace MercadoMultiverso.Orders.Application.Abstractions.Persistence;

public interface IOrderRepository
{
    Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default);
}
