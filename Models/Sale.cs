using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalWebSite.Models
{
    public class Sale
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public int OwnerId { get; set; }

        [Required]
        public int UnitId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal DiscountApplied { get; set; }

        public string? AddOnsJson { get; set; } // JSON string of selected AddOn objects

        [Column(TypeName = "decimal(18, 2)")]
        public decimal PartialPayment { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal RemainingBalance { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Partial, Completed

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(1000)]
        public string? Notes { get; set; }
        
        [Timestamp]
        public byte[]? RowVersion { get; set; }

        // Navigation properties
        public virtual OwnerProfile? Owner { get; set; }
        public virtual Unit? Unit { get; set; }
        public virtual Customer? Customer { get; set; }
        public virtual Receipt? Receipt { get; set; }
    }
}
