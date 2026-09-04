using MercadoMultiverso.Orders.Application.Orders.Events;
using MercadoMultiverso.Orders.Infrastructure.Messaging.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MercadoMultiverso.Orders.Infrastructure.Persistence.Outbox;

public sealed class OutboxProcessor : BackgroundService
{
    private static readonly TimeSpan ProcessingInterval = 
        TimeSpan.FromSeconds(5);

    private const int BatchSize = 20;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly KafkaProducer _kafkaProducer;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(IServiceScopeFactory scopeFactory, KafkaProducer kafkaProducer, ILogger<OutboxProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingMessagesAsync(
                    stoppingToken);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "An error occurred while processing the outbox.");
            }

            await Task.Delay(
                ProcessingInterval,
                stoppingToken);
        }
    }

    private async Task ProcessPendingMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope =
            _scopeFactory.CreateScope();

        var dbContext =
            scope.ServiceProvider
                .GetRequiredService<OrdersDbContext>();

        var messages =
            await dbContext.OutboxMessages
                .Where(message =>
                    message.ProcessedOnUtc == null)
                .OrderBy(message =>
                    message.OccurredOnUtc)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await PublishMessageAsync(
                    message,
                    cancellationToken);

                message.MarkAsProcessed();

                await dbContext.SaveChangesAsync(
                    cancellationToken);

                _logger.LogInformation(
                    "Outbox message {OutboxMessageId} was processed.",
                    message.Id);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to process outbox message {OutboxMessageId}.",
                    message.Id);
            }
        }
    }

    private async Task PublishMessageAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        if (message.Type ==
            nameof(OrderCreatedIntegrationEvent))
        {
            var orderCreated =
                JsonSerializer.Deserialize<OrderCreatedIntegrationEvent>(
                    message.Content)
                ?? throw new InvalidOperationException(
                    $"Unable to deserialize outbox message '{message.Id}'.");

            await _kafkaProducer.PublishAsync(
                KafkaTopics.OrdersCreated,
                orderCreated.OrderId.ToString(),
                message.Content,
                cancellationToken);

            return;
        }

        throw new InvalidOperationException(
            $"Unknown outbox message type '{message.Type}'.");
    }
}


