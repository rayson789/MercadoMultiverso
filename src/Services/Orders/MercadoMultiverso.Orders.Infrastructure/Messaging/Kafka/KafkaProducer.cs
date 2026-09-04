using Confluent.Kafka;
using Microsoft.Extensions.Configuration;

namespace MercadoMultiverso.Orders.Infrastructure.Messaging.Kafka;

public sealed class KafkaProducer : IDisposable
{
    private readonly IProducer<string, string> _producer;

    public KafkaProducer(IConfiguration configuration)
    {
        var bootstrapServers =
            configuration["Kafka:BootstrapServers"]
            ?? throw new InvalidOperationException(
                "Kafka BootstrapServers is not configured.");

        var producerConfig =
            new ProducerConfig
            {
                BootstrapServers = bootstrapServers,

                Acks = Acks.All,

                EnableIdempotence = true
            };

        _producer =
            new ProducerBuilder<string, string>(
                producerConfig)
                .Build();
    }

    public async Task PublishAsync(string topic, string key, string value, CancellationToken cancellationToken = default)
    {
        var message =
            new Message<string, string>
            {
                Key = key,
                Value = value
            };

        await _producer.ProduceAsync(
            topic,
            message,
            cancellationToken);
    }

    public void Dispose()
    {
        _producer.Dispose();
    }
}
