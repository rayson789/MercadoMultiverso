using MercadoMultiverso.Orders.Application.Abstractions.Messaging;
using System.Text.Json;

namespace MercadoMultiverso.Orders.Infrastructure.Persistence.Outbox;

public sealed class OutboxWriter : IOutboxWriter
{
    private readonly OrdersDbContext _dbContext;

    public OutboxWriter(
        OrdersDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync<T>(T message, DateTime occurredOnUtc, CancellationToken cancellationToken = default) where T : class
    {
        var content = JsonSerializer.Serialize(message);

        var outboxMessage = new OutboxMessage(
            Guid.NewGuid(),
            typeof(T).Name,
            content,
            occurredOnUtc);

        await _dbContext.OutboxMessages.AddAsync(
            outboxMessage,
            cancellationToken);
    }
}
