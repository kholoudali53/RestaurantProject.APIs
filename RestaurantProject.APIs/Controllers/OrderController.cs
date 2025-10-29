using Microsoft.AspNetCore.Mvc;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Dtos.OrdersDto;

namespace RestaurantProject.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderServices _orderService;

        public OrderController(IOrderServices orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("GetAllOrders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        [HttpPost("CreateOrder")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto createOrder)
        {
            var order = await _orderService.CreateOrderAsync(createOrder);
            return Ok(order);
        }
    }
}
