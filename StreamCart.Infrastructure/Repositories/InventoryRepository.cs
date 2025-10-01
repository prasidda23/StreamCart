using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Entities.StreamCart.Core.Entities;
using StreamCart.Core.Interfaces.Repositories;
using StreamCart.Infrastructure.Database;
using StreamCart.Infrastructure.Database.DatabaseContextFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly DatabaseContextFactory<InventoryDbContext> _contextFactory;

        public InventoryRepository(DatabaseContextFactory<InventoryDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddInventoryAsync(string productId, int quantity)
        {
            using InventoryDbContext context = _contextFactory.CreateDbContext();

            var item = await context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);

            context.InventoryItems.Add(new InventoryItem
            {
                Id = Guid.NewGuid(),
                ProductId = item.ProductId,
                Quantity = 0 - item.Quantity,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

        }

        public async Task DeductStockAsync(string productId, int quantity)
        {
            using InventoryDbContext context = _contextFactory.CreateDbContext();

            var item = await context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);

            if (item != null)
            {
                item.Quantity -= quantity;
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsInventoryExists(string productId)
        {
            using InventoryDbContext context = _contextFactory.CreateDbContext();

            var item = await context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);

            if(item != null)
                return true;

            return false;

        }
    }
}
