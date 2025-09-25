using Confluent.Kafka;
using StreamCart.Orders.Models;
using System.Text.Json;

namespace StreamCart.Orders.Services
{
    public class KafkaProducer
    {
        private readonly IProducer<Null, string> _producer;
        private const string topic = "Orders";

        public KafkaProducer()
        {
            var config = new ProducerConfig()
            {
                BootstrapServers = "localhost:29092,localhost:29093,localhost:29094",
                Acks = Acks.All,
            };

            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task ProduceAsync(OrderCreated order)
        {
           var value = JsonSerializer.Serialize(order);
            try
            {
                var deliveryResult = await _producer.ProduceAsync(topic,
                    new Message<Null, string> { Value = value }).ConfigureAwait(false);

                Console.WriteLine($"Message delivered to {deliveryResult.TopicPartitionOffset}");
            }
            catch (ProduceException<Null, string> ex)
            {
                Console.WriteLine($"Delivery failed: {ex.Error.Reason}");
            }
        }


    }
}
