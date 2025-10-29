using ECommerce.Data;
using ECommerce.DTOs.Order;
using ECommerce.DTOs.Payment;
using ECommerce.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class OrderService
    {
        private readonly ECommerceDbContext _context;
        private readonly IPaymentService _paymentService;
        private readonly ILogger<OrderService> _logger;

        public OrderService(ECommerceDbContext context, IPaymentService paymentService, ILogger<OrderService> logger)
        {
            _context = context;
            _paymentService = paymentService;
            _logger = logger;
        }

        public async Task<CreateOrderResponseDto> CreateOrderAsync(int userId, CreateOrderDto createOrderDto)
        {
            // 使用数据库事务确保操作的原子性
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. 查找用户的购物车和有效的商品
                var cart = await _context.Carts
                    .Include(c => c.Items.Where(i => i.Status)) // 只加载有效的购物车项
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                var activeCartItems = cart?.Items;

                if (cart == null || activeCartItems == null || !activeCartItems.Any())
                {
                    throw new InvalidOperationException("Cart is empty.");
                }

                // 2. 检查库存并准备订单项 (注意：此处不再扣减库存)
                var orderItems = new List<OrderItem>();
                foreach (var ci in activeCartItems)
                {
                    if (ci.Product == null) throw new InvalidOperationException($"Product with ID {ci.ProductId} not found.");
                    if (ci.Product.Stock < ci.Quantity)
                    {
                        _logger.LogWarning("Order creation failed for user {UserId}: Product '{ProductName}' (ID: {ProductId}) is out of stock.", userId, ci.Product.Name, ci.ProductId);
                        throw new InvalidOperationException($"Product '{ci.Product.Name}' is out of stock for the requested quantity.");
                    }

                    orderItems.Add(new OrderItem
                    {
                        // 关联 Product 实体，以便后续可以访问商品信息
                        ProductId = ci.ProductId,
                        Quantity = ci.Quantity,
                        UnitPrice = ci.PriceSnapshot, // 使用购物车中的价格快照
                        Product = ci.Product, // 关联 Product 实体
                    });
                }

                // 3. 创建订单实体
                var order = new Order
                {
                    UserId = userId,
                    Receiver = createOrderDto.Receiver,
                    Phone = createOrderDto.Phone,
                    ShippingAddress = createOrderDto.ShippingAddress,
                    Status = OrderStatus.Pending.ToString(),
                    PaymentMethod = createOrderDto.PaymentMethod,
                    TotalPrice = orderItems.Sum(oi => oi.UnitPrice * oi.Quantity), // Calculate total price from order items
                    CreatedAt = DateTime.UtcNow, // 显式设置创建时间
                    UpdatedAt = DateTime.UtcNow,  // 显式设置更新时间
                    OrderItems = orderItems
                };

                _context.Orders.Add(order);

                // 4. 清空购物车 (软删除)
                foreach (var item in activeCartItems)
                {
                    item.Status = false;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync(); // 提交事务

                _logger.LogInformation("Successfully created Order {OrderId} for User {UserId}.", order.Id, userId);
                // 5. 创建支付链接
                var paymentUrl = await _paymentService.CreatePaymentUrlAsync(order);

                // 6. 准备返回给前端的数据
                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice,
                    Status = order.Status,
                    PaymentMethod = order.PaymentMethod,
                    CreatedAt = order.CreatedAt,
                    Items = order.OrderItems.Select(oi => new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        ProductName = oi.Product?.Name ?? string.Empty,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice
                    }).ToList()
                };

                return new CreateOrderResponseDto
                {
                    Order = orderDto,
                    PaymentUrl = paymentUrl
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating an order for User {UserId}.", userId);
                await transaction.RollbackAsync(); // 如果出错，回滚所有更改
                throw; // 重新抛出异常
            }
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersAsync(int userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    TotalPrice = o.TotalPrice,
                    Status = o.Status.ToString(),
                    PaymentMethod = o.PaymentMethod, // 新增字段
                    ShippingAddress = o.ShippingAddress,
                    Receiver = o.Receiver,
                    Phone = o.Phone,
                    CreatedAt = o.CreatedAt, // 现在是非空 DateTime
                    Items = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        ProductName = oi.Product!.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice
                    }).ToList()
                }).ToListAsync();
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId)
        {
            var order = await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    TotalPrice = o.TotalPrice,
                    Status = o.Status.ToString(),
                    PaymentMethod = o.PaymentMethod,
                    ShippingAddress = o.ShippingAddress,
                    Receiver = o.Receiver,
                    Phone = o.Phone,
                    CreatedAt = o.CreatedAt,
                    Items = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        ProductName = oi.Product!.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice
                    }).ToList()
                }).FirstOrDefaultAsync();

            return order;
        }

        // 定义一个更具描述性的返回结果
        public enum PaymentNotificationResult
        {
            Success, // 成功处理
            OrderNotFoundOrAlreadyProcessed, // 订单不存在或已处理
            StockNotEnough, // 库存不足
            SystemError // 系统异常
        }
        public async Task<bool> HandlePaymentNotificationAsync(PaymentNotificationDto notification)
        {
            // 在真实场景中，这里应该有签名验证，以确保请求来自可信的支付网关

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .FirstOrDefaultAsync(o => o.Id == notification.OrderId);

                if (order == null || order.Status != OrderStatus.Pending.ToString())
                {
                    // 订单不存在或已处理，直接返回成功，避免支付网关重复通知
                    return true;
                }

                if (notification.Success)
                {
                    // 1. 更新订单状态
                    order.Status = OrderStatus.Paid.ToString();
                    order.UpdatedAt = DateTime.UtcNow;

                    // 2. 扣减库存
                    foreach (var item in order.OrderItems)
                    {
                        if (item.Product != null)
                        {
                            // 在扣减库存前再次检查，这是一个非常重要的保险措施
                            if (item.Product.Stock < item.Quantity)
                            {
                                _logger.LogError("Critical: Stock not enough for Product {ProductId} on paid Order {OrderId}. Transaction will be rolled back.", item.ProductId, order.Id);
                                throw new InvalidOperationException($"Stock not enough for product {item.Product.Name} when processing payment notification.");
                            }
                            item.Product.Stock -= item.Quantity;
                            _logger.LogInformation("Stock for Product {ProductId} reduced by {Quantity} for Order {OrderId}.", item.ProductId, item.Quantity, order.Id);
                        }
                    }
                    await _context.SaveChangesAsync();
                }
                await transaction.CommitAsync();
                _logger.LogInformation("Payment notification for OrderId {OrderId} processed successfully.", order.Id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during payment notification processing for OrderId: {OrderId}. Transaction rolled back.", notification.OrderId);
                await transaction.RollbackAsync(); // 发生任何错误都回滚
                return false; // 返回失败，支付网关可能会重试
            }
        }
    }
}