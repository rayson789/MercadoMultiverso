namespace MercadoMultiverso.Orders.Application.Abstractions.Messaging;

public interface IOutboxWriter
{
    Task AddAsync<T>(
        T message,
        DateTime occurredOnUtc,
        CancellationToken cancellationToken = default)
        where T : class;
}
