using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Entities;
using StreamCart.Core.Interfaces.Repositories;
using StreamCart.Infrastructure.Database;

namespace StreamCart.Infrastructure.Repositories
{

    public class OrderRepository : IOrderRepository
    {
        private readonly StreamCartDbContext _dbContext;

        public OrderRepository(StreamCartDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddOrderAsync(Order order)
        {
            await _dbContext.Orders.AddAsync(order);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(string externalReference)
        {
            return await _dbContext.Orders.AnyAsync(o => o.CustomerId == externalReference);
        }

        public async Task<Order?> GetOrderByIdAsync(Guid orderId)
        {
            return await _dbContext.Orders.Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }
    }
}
