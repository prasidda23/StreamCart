using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using StreamCart.Core.Interfaces.Kafka;
using StreamCart.Infrastructure.Configurations;
using System.Text.Json;

namespace StreamCart.Infrastructure.Kafka
{
    public class KafkaConsumer : IKafkaConsumer
    {
        private readonly KafkaSettings _kafkaSettings;
        private readonly RetrySettings _retrySettings;
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<KafkaConsumer> _logger;

        public KafkaConsumer(
            IOptions<KafkaSettings> kafkaOptions,
            IOptions<RetrySettings> retryOptions,
            ILogger<KafkaConsumer> logger)
        {
            _kafkaSettings = kafkaOptions.Value;
            _retrySettings = retryOptions.Value;
            _logger = logger;

            var config = new ConsumerConfig
            {
                BootstrapServers = _kafkaSettings.BootstrapServers,
                GroupId = _kafkaSettings.ConsumerGroups["OrderConsumer"],
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false
            };

            _consumer = new ConsumerBuilder<string, string>(config).Build();
            _consumer.Subscribe(_kafkaSettings.Topics["OrderCreated"]);
        }

        public void Consume<T>(Func<T, Task> onMessage, CancellationToken cancellationToken)
        {
            var retryPolicy = Policy.Handle<Exception>()
                .WaitAndRetryAsync(_retrySettings.MaxRetries,
                    attempt => TimeSpan.FromSeconds(Math.Pow(_retrySettings.BaseDelaySeconds, attempt)));

            Task.Run(async () =>
            {
                _logger.LogInformation("Kafka consumer started for topic {Topic}",_consumer.Subscription.FirstOrDefault());

                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        var result = _consumer.Consume(cancellationToken);
                        if (result != null)
                        {
                            var message = JsonSerializer.Deserialize<T>(result.Message.Value);

                            await retryPolicy.ExecuteAsync(async () =>
                            {
                                await onMessage(message);
                                _consumer.Commit(result);
                                _logger.LogInformation("Message consumed and committed: {Key}", result.Message.Key);
                            });
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Kafka consume error");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Unexpected error in Kafka consumer loop");
                    }
                }

                _logger.LogInformation("Kafka consumer stopping...");
            }, cancellationToken);
        }
    }
}
