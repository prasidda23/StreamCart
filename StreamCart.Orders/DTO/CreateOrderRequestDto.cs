namespace StreamCart.Order.API.DTO
{
    public class CreateOrderRequestDTO
    {
        public string CustomerId { get; set; } = string.Empty;
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
        public string? ExternalReference { get; set; }
    }
}
