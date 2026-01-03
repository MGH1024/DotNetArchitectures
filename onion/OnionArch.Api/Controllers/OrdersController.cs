using Microsoft.AspNetCore.Mvc;
using OnionArch.Application;

namespace OnionArch.Api.Controllers
{

    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(decimal price)
        {
            await _orderService.CreateOrderAsync(price);
            return Ok();
        }
    }

}
