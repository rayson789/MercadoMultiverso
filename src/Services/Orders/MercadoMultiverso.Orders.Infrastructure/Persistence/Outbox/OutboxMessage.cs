namespace MercadoMultiverso.Orders.Infrastructure.Persistence.Outbox;

public sealed class OutboxMessage
{
    public Guid Id { get; private set; }

    public string Type { get; private set; }

    public string Content { get; private set; }

    public DateTime OccurredOnUtc { get; private set; }

    public DateTime? ProcessedOnUtc { get; private set; }

    private OutboxMessage()
    {
        Type = null!;
        Content = null!;
    }

    public OutboxMessage(Guid id, string type, string content, DateTime occurredOnUtc)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "Outbox message id is required.",
                nameof(id));
        }

        if (string.IsNullOrWhiteSpace(type))
        {
            throw new ArgumentException(
                "Outbox message type is required.",
                nameof(type));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException(
                "Outbox message content is required.",
                nameof(content));
        }

        Id = id;
        Type = type;
        Content = content;
        OccurredOnUtc = occurredOnUtc;
    }

    public void MarkAsProcessed()
    {
        ProcessedOnUtc = DateTime.UtcNow;
    }
}
