namespace ECommerce.DTOs.Cart
{
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal PriceSnapshot { get; set; } // 加入购物车时的价格
        public decimal CurrentPrice { get; set; } // 商品当前实时价格
        public string ImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}