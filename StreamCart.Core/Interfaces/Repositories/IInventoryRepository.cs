using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Core.Interfaces.Repositories
{

    public interface IInventoryRepository
    {
        Task DeductStockAsync(string productId, int quantity);
        Task AddInventoryAsync(string productId, int quantity);
        Task<bool> IsInventoryExists(string productId);
    }

}
