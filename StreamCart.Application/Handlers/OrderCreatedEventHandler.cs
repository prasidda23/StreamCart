using Microsoft.Extensions.Logging;
using StreamCart.Application.Core;
using StreamCart.Core.Interfaces.Handler;
using StreamCart.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task HandleAsync(OrderCreatedEvent @event)
        {
            _logger.LogInformation($"Handling OrderCreatedEvent for OrderId: {@event.OrderId}");

            foreach (var item in @event.Items)
            {
                await _repository.DeductStockAsync(item.ProductId, item.Quantity);
            }
        }
}
