using ECommerce.Data;
using ECommerce.DTOs.Cart;
using ECommerce.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class CartService
    {
        private readonly ECommerceDbContext _context;

        public CartService(ECommerceDbContext context)
        {
            _context = context;
        }

        // 核心方法：获取或创建用户的购物车
        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<CartDto> GetCartAsync(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);

            // 如果购物车存在但没有商品，直接返回空购物车
            if (cart == null)
            {
                return new CartDto();
            }

            var cartItems = await _context.CartItems
                .Where(ci => ci.CartId == cart.Id && ci.Status) // 筛选有效商品
                .Include(ci => ci.Product)
                .Select(ci => new CartItemDto
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product!.Name,
                    PriceSnapshot = ci.PriceSnapshot, // 使用价格快照
                    CurrentPrice = ci.Product.Price,  // 使用商品当前价格
                    ImageUrl = ci.Product.ImageUrl,
                    Quantity = ci.Quantity
                }).ToListAsync();

            var grandTotal = cartItems.Sum(item => item.CurrentPrice * item.Quantity);

            return new CartDto { Items = cartItems, GrandTotal = grandTotal };
        }

        public async Task AddToCartAsync(int userId, AddToCartDto dto)
        {
            var cart = await GetOrCreateCartAsync(userId);
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null) throw new Exception("商品不存在");

            // 查找商品，无论其状态如何，因为我们可能需要恢复一个已删除的商品
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(i => i.CartId == cart.Id && i.ProductId == dto.ProductId);

            if (cartItem != null)
            {
                // 如果商品已被软删除，则恢复它
                if (!cartItem.Status)
                {
                    cartItem.Status = true;
                    cartItem.Quantity = dto.Quantity; // 重新添加时，数量设置为新传入的值
                    cartItem.PriceSnapshot = product.Price; // 关键：更新价格快照为当前价格
                } else {
                    // 商品已在购物车中，更新数量
                    cartItem.Quantity += dto.Quantity;
                }
                cartItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                // 商品不在购物车中，新增条目
                var newCartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    PriceSnapshot = product.Price, // 锁定当前价格
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow // 修正：在创建时也设置 UpdatedAt
                };
                _context.CartItems.Add(newCartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateCartItemAsync(int userId, int productId, UpdateCartItemDto dto)
        {
            var cart = await GetOrCreateCartAsync(userId);
            // 确保只更新状态为有效的商品
            var cartItem = cart.Items.FirstOrDefault(i => i.ProductId == productId && i.Status);

            if (cartItem == null) throw new Exception("购物车中不存在该商品");

            cartItem.Quantity = dto.Quantity;
            cartItem.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task RemoveFromCartAsync(int userId, int productId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            var cartItem = cart.Items.FirstOrDefault(i => i.ProductId == productId && i.Status);

            if (cartItem != null)
            {
                // 软删除：将状态更新为 false
                cartItem.Status = false;
                cartItem.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId); // 获取购物车
            var activeItems = cart.Items.Where(i => i.Status).ToList(); // 找到所有有效的商品
            if (activeItems.Any())
            {
                // 软删除所有有效商品
                activeItems.ForEach(item => { item.Status = false; item.UpdatedAt = DateTime.UtcNow; });
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetCartItemCountAsync(int userId)
        {
            // 查找用户的购物车，这里不需要创建，所以不用 GetOrCreateCartAsync
            var cart = await _context.Carts
                .AsNoTracking() // 只读操作，不需要跟踪实体
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return 0;
            }

            // 计算购物车中所有状态为 true 的商品的总数量
            return await _context.CartItems
                .Where(ci => ci.CartId == cart.Id && ci.Status).SumAsync(ci => ci.Quantity);
        }
    }
}