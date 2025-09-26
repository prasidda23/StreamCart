using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Core.Entities
{
    public class OrderItem
    {       
        public string ProductId { get; private set; } = string.Empty;
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }

        public OrderItem(string productId, int quantity, decimal price)
        {
            ProductId = productId;
            Quantity = quantity;
            Price = price;
        }
    }
    
}
