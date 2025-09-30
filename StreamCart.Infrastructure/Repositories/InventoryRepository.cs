using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Interfaces.Repositories;
using StreamCart.Infrastructure.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task DeductStockAsync(string productId, int quantity)
        {
            var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);

            if (item != null)
            {
                item.Quantity -= quantity;
                await _context.SaveChangesAsync();
            }
        }
    }
}
