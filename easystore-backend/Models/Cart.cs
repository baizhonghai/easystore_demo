using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Cart
    {
        public int Id { get; private set; }
        public int UserId { get; set; }
        public virtual User? User { get; set; }
        public virtual ICollection<CartItem> Items { get; set; } = new List<CartItem>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}