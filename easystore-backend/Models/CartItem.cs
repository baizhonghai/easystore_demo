using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Models
{
    public class CartItem
    {
        public int Id { get; private set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal PriceSnapshot { get; set; }

        public bool Status { get; set; } = true;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual Cart? Cart { get; set; }
        public virtual Product? Product { get; set; }
    }
}