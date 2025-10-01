using Microsoft.Extensions.Logging;
using StreamCart.Core.Events;
using StreamCart.Core.Interfaces.Handler;
using StreamCart.Core.Interfaces.Repositories;

namespace StreamCart.Application.Handlers
{
    public class OrderCreatedEventHandler : IEventHandler<OrderCreatedEvent>
    {
        private readonly IInventoryRepository _repository;
        private readonly ILogger<OrderCreatedEventHandler> _logger;

        public OrderCreatedEventHandler(IInventoryRepository repository, ILogger<OrderCreatedEventHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task HandleAsync(OrderCreatedEvent @event, CancellationToken token)
        {
            _logger.LogInformation($"Handling OrderCreatedEvent for OrderId: {@event.OrderId}");

            foreach (var item in @event.Items)
            {
                var isInventoryExists = await _repository.IsInventoryExists(item.ProductId);

                if (isInventoryExists)
                {
                    await _repository.DeductStockAsync(item.ProductId, item.Quantity);

                }
                else
                {
                    await _repository.AddInventoryAsync(item.ProductId, item.Quantity);

                }
            }
        }
    }
}
