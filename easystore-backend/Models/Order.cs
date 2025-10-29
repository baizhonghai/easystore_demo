using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Models
{
    public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Order
    {
        public int Id { get; private set; }
        public int UserId { get; set; }
        public virtual User? User { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; }
        [Column(TypeName = "nvarchar(50)")] // 匹配数据库 NVARCHAR(50)
        public string Status { get; set; } = OrderStatus.Pending.ToString(); // 数据库默认值 'Pending'
        
        [StringLength(50)] // 匹配数据库 NVARCHAR(50) NULL
        public string? PaymentMethod { get; set; } // 数据库中允许 NULL

        public string ShippingAddress { get; set; } = string.Empty;

        [Required, StringLength(100)] // 匹配数据库 NVARCHAR(100) NOT NULL
        public string Receiver { get; set; } = string.Empty;

        [Required, StringLength(50)] // 匹配数据库 NVARCHAR(50) NOT NULL
        public string Phone { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } // 数据库有默认值，C# 不需赋值
        public DateTime UpdatedAt { get; set; } // 数据库有默认值，C# 不需赋值
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}