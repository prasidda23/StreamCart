using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Entities;
using StreamCart.Core.Interfaces.Repositories;
using StreamCart.Infrastructure.Database;
using StreamCart.Infrastructure.Database.DatabaseContextFactory;

namespace StreamCart.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DatabaseContextFactory<OrderDbContext> _contextFactory;

        public OrderRepository(DatabaseContextFactory<OrderDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddOrderAsync(Order order)
        {
            using OrderDbContext context = _contextFactory.CreateDbContext();

            await context.Orders.AddAsync(order);
            await context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(string externalReference)
        {
            using OrderDbContext context = _contextFactory.CreateDbContext();

            return await context.Orders.AnyAsync(o => o.CustomerId == externalReference);
        }

        public async Task<Order?> GetOrderByIdAsync(Guid orderId)
        {
            using OrderDbContext context = _contextFactory.CreateDbContext();

            return await context.Orders.Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }
    }
}
