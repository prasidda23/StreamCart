using StreamCart.Application.Events;
using StreamCart.Core.Entities;
using StreamCart.Core.Interfaces.Kafka;
using StreamCart.Core.Interfaces.Repositories;
using StreamCart.Infrastructure.Configurations;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace StreamCart.Application.Logic
{
    public class CreateOrderLogic
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IKafkaProducer _kafkaProducer;
        private readonly ILogger<CreateOrderLogic> _logger;
        private string _orderCreatedTopic;

        public CreateOrderLogic(IOrderRepository orderRepository, IKafkaProducer kafkaProducer, IOptions<KafkaSettings> options, ILogger<CreateOrderLogic> logger)
        {
            _orderCreatedTopic = options.Value.Topics["OrderCreated"];
            _orderRepository = orderRepository;
            _kafkaProducer = kafkaProducer;
            _logger = logger;
        }

        public async Task<Guid> ExecuteAsync(string customerId, List<OrderItem> items, string externalReference)
        {
            // Idempotency check
            if (await _orderRepository.ExistsAsync(externalReference))
            {
                _logger.LogWarning("Duplicate order attempt detected for ExternalReference: {ExternalReference}", externalReference);
                throw new InvalidOperationException("Order with this reference already exists.");
            }

            _logger.LogInformation("Creating order for CustomerId: {CustomerId} with ExternalReference: {ExternalReference}", customerId, externalReference);

            // Create order
            var order = new Order(customerId, items);


            // Persist to DB
            await _orderRepository.AddOrderAsync(order);


            // Publish event
            var orderEvent = new OrderCreatedEvent
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt
            };


            await _kafkaProducer.PublishAsync(_orderCreatedTopic, order.OrderId.ToString(), orderEvent);
            _logger.LogInformation("Order created and published to Kafka: {OrderId}", order.OrderId);

            return order.OrderId;
        }
    }
}
