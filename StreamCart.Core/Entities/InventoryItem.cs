using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Core.Entities
{
    namespace StreamCart.Core.Entities
    {
        public class InventoryItem
        {
            public Guid Id { get; set; }
            public string ProductId { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set;}
        }
    }

}
