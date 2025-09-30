using Microsoft.AspNetCore.Mvc;
using StreamCart.Order.API.DTO;
using StreamCart.Application.Logic;
using StreamCart.Core.Entities;

namespace StreamCart.Order.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly CreateOrderLogic _createOrderLogic;

        public OrderController(CreateOrderLogic createOrderLogic)
        {
            _createOrderLogic = createOrderLogic;
        }


        /// <summary>
        /// Creates a new order with the given items
        /// </summary>
        /// <param name="request">Order request with customerId and items</param>
        /// <returns>Created orderId</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDTO request)
        {
            if (request.Items == null || !request.Items.Any())
                return BadRequest("Order must contain at least one item.");


            var orderItems = request.Items.Select(i => new OrderItem(i.ProductId, i.Quantity, i.Price)).ToList();


            var orderId = await _createOrderLogic.ExecuteAsync(request.CustomerId, orderItems, request.ExternalReference);


            return Ok(new CreateOrderResponseDto { OrderId = orderId });
        }
    }
}
