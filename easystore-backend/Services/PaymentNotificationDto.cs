using System.ComponentModel.DataAnnotations;

namespace ECommerce.DTOs.Payment
{
    public class PaymentNotificationDto
    {
        [Required]
        public int OrderId { get; set; }
        [Required]
        public bool Success { get; set; }
        // 支付网关通常还会包含交易ID、金额、签名等字段用于验证
        // public string TransactionId { get; set; }
        // public string Signature { get; set; }
    }
}