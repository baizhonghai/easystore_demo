namespace ECommerce.DTOs.Order
{
    public class CreateOrderResponseDto
    {
        public OrderDto Order { get; set; } = null!;
        public string PaymentUrl { get; set; } = string.Empty;
    }
}