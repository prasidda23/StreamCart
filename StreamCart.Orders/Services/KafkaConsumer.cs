using Confluent.Kafka;
using StreamCart.Orders.Models;
using System.Text.Json;

namespace StreamCart.Orders.Services
{
    public class KafkaConsumer : BackgroundService
    {
        private readonly IConsumer<Ignore, string> _consumer;
        private const string topic = "Orders";

        public KafkaConsumer()
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:29092", // internal listener for Docker
                GroupId = "orders-consumer-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _consumer = new ConsumerBuilder<Ignore, string>(config).Build();
            _consumer.Subscribe(topic);

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield(); // ✅ ensures API starts first

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = _consumer.Consume(stoppingToken);

                    if (result?.Message != null)
                    {
                        var order = JsonSerializer.Deserialize<OrderCreated>(result.Message.Value);

                        Console.WriteLine($"✅ Order received: {order?.OrderId} | {order?.CustomerName}");

                        // TODO: Save to DB or trigger business logic
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Graceful shutdown
            }
            finally
            {
                _consumer.Close();
            }
        }
    }
}
