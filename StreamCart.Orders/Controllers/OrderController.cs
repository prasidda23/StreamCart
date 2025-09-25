using Microsoft.AspNetCore.Mvc;
using StreamCart.Orders.Models;
using StreamCart.Orders.Services;

namespace StreamCart.Orders.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly KafkaProducer _producer;

        public OrderController(KafkaProducer producer)
        {
            _producer = producer;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderCreated order)
        {
            await _producer.ProduceAsync(order);
            return Ok(new { Status = "Order Published", Order = order });
        }
    }
}
