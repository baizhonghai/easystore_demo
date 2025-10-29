using ECommerce.DTOs.Cart;
using ECommerce.Services;
using ECommerce.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/cart")]
    [Authorize] // 保护此控制器下的所有接口，必须登录才能访问
    [ServiceFilter(typeof(LogActionParametersAttribute))]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: api/cart - 查询购物车
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetUserId();
            var cart = await _cartService.GetCartAsync(userId);
            return Ok(cart);
        }

        // GET: api/cart/count - 查询购物车商品总数
        [HttpGet("count")]
        public async Task<IActionResult> GetCartItemCount()
        {
            var userId = GetUserId();
            var count = await _cartService.GetCartItemCountAsync(userId);
            // 直接返回一个包含 count 属性的匿名对象，方便前端解析
            return Ok(new { count });
        }

        // POST: api/cart/items - 添加商品
        [HttpPost("items")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            var userId = GetUserId();
            await _cartService.AddToCartAsync(userId, dto);
            return Ok();
        }

        // PUT: api/cart/items/{productId} - 修改数量
        [HttpPut("items/{productId}")]
        public async Task<IActionResult> UpdateCartItem(int productId, [FromBody] UpdateCartItemDto dto)
        {
            var userId = GetUserId();
            await _cartService.UpdateCartItemAsync(userId, productId, dto);
            return Ok();
        }

        // DELETE: api/cart/items/{productId} - 删除商品
        [HttpDelete("items/{productId}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var userId = GetUserId();
            await _cartService.RemoveFromCartAsync(userId, productId);
            return NoContent();
        }

        // DELETE: api/cart - 清空购物车
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetUserId();
            await _cartService.ClearCartAsync(userId);
            return NoContent();
        }
    }
}