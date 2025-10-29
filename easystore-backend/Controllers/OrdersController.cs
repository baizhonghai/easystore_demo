using ECommerce.DTOs.Order;
using ECommerce.DTOs.Payment;
using ECommerce.Filters;
using ECommerce.Services;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    [ServiceFilter(typeof(LogActionParametersAttribute))]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<ActionResult<CreateOrderResponseDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            var userId = GetUserId();
            var response = await _orderService.CreateOrderAsync(userId, createOrderDto);
            // Return a 201 Created response with the location of the new resource
            return CreatedAtAction(nameof(GetOrderById), new { id = response.Order.Id }, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var userId = GetUserId();
            var orders = await _orderService.GetOrdersAsync(userId);
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userId = GetUserId();
            var order = await _orderService.GetOrderByIdAsync(id, userId);

            if (order == null)
            {
                return NotFound(); // 订单不存在或不属于该用户
            }

            return Ok(order);
        }

        [HttpPost("payment-notify")]
        [AllowAnonymous] // 允许匿名访问，因为这是给支付网关调用的
        public async Task<IActionResult> PaymentNotify([FromBody] PaymentNotificationDto notification)
        {
            try
            {
                var success = await _orderService.HandlePaymentNotificationAsync(notification);
                if (success)
                {
                    return Ok("Notification received.");
                }
                return BadRequest("Invalid notification data.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error while processing notification.");
            }
        }
    }
}