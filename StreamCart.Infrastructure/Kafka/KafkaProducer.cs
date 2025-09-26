using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.Extensions.Options;
using StreamCart.Core.Interfaces.Kafka;
using StreamCart.Infrastructure.Configurations;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Infrastructure.Kafka
{
    public class KafkaProducer : IKafkaProducer
    {
        private readonly KafkaSettings _kafkaSettings;
        private readonly RetrySettings _retrySettings;
        private readonly IProducer<string, string> _producer;
        public KafkaProducer(IOptions<KafkaSettings> kafkaOptions, IOptions<RetrySettings> retryOptions)
        {
            _kafkaSettings = kafkaOptions.Value;
            _retrySettings = retryOptions.Value;

            var config = new ProducerConfig
            {
                BootstrapServers = _kafkaSettings.BootstrapServers,
                Acks = Acks.All,
                EnableIdempotence = true

            };

            _producer = new ProducerBuilder<string,string>(config).Build(); 
        }

        public async Task PublishAsync<T>(string topic, string key, T message)
        {
            var jsonMessage = System.Text.Json.JsonSerializer.Serialize(message);


            var retryPolicy = Policy.Handle<Exception>()
            .WaitAndRetryAsync(_retrySettings.MaxRetries, attempt => TimeSpan.FromSeconds(Math.Pow(_retrySettings.BaseDelaySeconds, attempt)));


            await retryPolicy.ExecuteAsync(async () =>
            {
                var deliveryResult = await _producer.ProduceAsync(topic, new Message<string, string> { Key = key, Value = jsonMessage });


                if (deliveryResult.Status != PersistenceStatus.Persisted)
                    throw new Exception($"Kafka message not persisted for topic {topic}");
            });
        }
    }
}
