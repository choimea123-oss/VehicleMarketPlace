using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalWebSite.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        [Required]
        public int CartId { get; set; }

        [Required]
        public int UnitId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal UnitPrice { get; set; }

        public string? AddOnsJson { get; set; } // JSON string of selected AddOn objects

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? DiscountApplied { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Subtotal { get; set; }

        public int Quantity { get; set; } = 1;


        // Navigation properties
        public virtual Cart? Cart { get; set; }
        public virtual Unit? Unit { get; set; }
    }
}
