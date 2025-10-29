using System.ComponentModel.DataAnnotations;

namespace ECommerce.DTOs.Order
{
    public class CreateOrderDto
    {
        [Required(ErrorMessage = "Receiver name is required.")]
        [StringLength(100)] // 匹配数据库 NVARCHAR(100)
        public string Receiver { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(50)] // 匹配数据库 NVARCHAR(50)
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Shipping address is required.")]
        [StringLength(255)] // 匹配数据库 NVARCHAR(255)
        public string ShippingAddress { get; set; } = string.Empty;

        [StringLength(50)] // 匹配数据库 NVARCHAR(50) NULL
        public string? PaymentMethod { get; set; } // 允许为空
    }
}
