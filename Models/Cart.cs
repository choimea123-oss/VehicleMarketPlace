using System.ComponentModel.DataAnnotations;

namespace FinalWebSite.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [Required]
        public string CustomerId { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
