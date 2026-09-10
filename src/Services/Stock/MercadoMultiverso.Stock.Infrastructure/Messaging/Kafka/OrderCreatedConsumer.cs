using Confluent.Kafka;
using MercadoMultiverso.Stock.Infrastructure.Messaging.kafka.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MercadoMultiverso.Stock.Infrastructure.Messaging.kafka;
public sealed class OrderCreatedConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(IConfiguration configuration, ILogger<OrderCreatedConsumer> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var bootstrapServers =
            _configuration["Kafka:BootstrapServers"]
            ?? throw new InvalidOperationException(
                "Kafka BootstrapServers is not configured.");

        var groupId =
            _configuration["Kafka:GroupId"]
            ?? throw new InvalidOperationException(
                "Kafka GroupId is not configured.");

        var consumerConfig =
            new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = groupId,

                AutoOffsetReset =
                    AutoOffsetReset.Earliest,

                EnableAutoCommit = false
            };

        using var consumer =
            new ConsumerBuilder<string, string>(
                consumerConfig)
                .Build();

        consumer.Subscribe(
            KafkaTopics.OrdersCreated);

        _logger.LogInformation(
            "Stock consumer started. Listening to topic {Topic}.",
            KafkaTopics.OrdersCreated);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var consumeResult =
                    consumer.Consume(stoppingToken);

                ProcessMessage(
                    consumeResult.Message.Value);

                consumer.Commit(
                    consumeResult);
            }
        }
        catch (OperationCanceledException)
        {
            // Worker está sendo encerrado.
        }
        finally
        {
            consumer.Close();
        }

        return Task.CompletedTask;
    }

    private void ProcessMessage(string content)
    {
        var orderCreated =
            JsonSerializer.Deserialize<OrderCreatedMessage>(
                content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })
            ?? throw new InvalidOperationException(
                "Unable to deserialize OrderCreated message.");

        _logger.LogInformation(
            "OrderCreated received. Order {OrderId} with {ItemCount} item(s).",
            orderCreated.OrderId,
            orderCreated.Items.Count);

        foreach (var item in orderCreated.Items)
        {
            _logger.LogInformation(
                "Product {ProductId} - Quantity {Quantity}.",
                item.ProductId,
                item.Quantity);
        }
    }
}
