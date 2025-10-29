namespace ECommerce.DTOs.Cart
{
    public class CartDto
    {
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
        public decimal GrandTotal { get; set; }
    }
}