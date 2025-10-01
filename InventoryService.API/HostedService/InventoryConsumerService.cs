using StreamCart.Core.Events;
using StreamCart.Core.Interfaces.Handler;
using StreamCart.Core.Interfaces.Kafka;
using StreamCart.Inventory.API.DTO;

namespace StreamCart.Inventory.API.HostedService
{
    public class InventoryConsumerService : BackgroundService
    {
        private readonly IKafkaConsumer _kafkaConsumer;
        private readonly IServiceScopeFactory _scopeFactory;

        public InventoryConsumerService(IKafkaConsumer kafkaConsumer, IServiceScopeFactory scopeFactory)
        {
            _kafkaConsumer = kafkaConsumer;
            _scopeFactory = scopeFactory;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _kafkaConsumer.Consume<OrderCreatedEventDto>(async orderEvent =>
            {
                // Create a scope per message
                using (var scope = _scopeFactory.CreateScope())
                {
                    var eventHandler = scope.ServiceProvider.GetRequiredService<IEventHandler<OrderCreatedEvent>>();

                    var orderCreatedEvent = new OrderCreatedEvent
                    {
                        OrderId = orderEvent.OrderId,
                        CustomerId = orderEvent.CustomerId,
                        TotalAmount = orderEvent.TotalAmount,
                        CreatedAt = orderEvent.CreatedAt,
                        Items = orderEvent.Items,
                    };

                    await eventHandler.HandleAsync(orderCreatedEvent, stoppingToken);
                }
            }, stoppingToken);

            return Task.CompletedTask;
        }
    }
}
