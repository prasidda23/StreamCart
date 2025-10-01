using StreamCart.Core.Entities;

namespace StreamCart.Inventory.API.DTO
{
    public class OrderCreatedEventDto
    {
        public Guid OrderId { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderItem> Items { get; private set; } = new List<OrderItem>();
    }
}
