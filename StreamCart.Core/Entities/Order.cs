using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Core.Entities
{
    public class Order
    {
        public Guid OrderId { get; private set; } = Guid.NewGuid();
        public string CustomerId { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; private set; }
        public List<OrderItem> Items { get; private set; } = new List<OrderItem>();

        protected Order() { }

        public Order(string customerId, List<OrderItem> items)
        {
            CustomerId = customerId;
            Items = items;
            TotalAmount = items.Sum(i => i.Quantity * i.Price);
        }
    }
}
