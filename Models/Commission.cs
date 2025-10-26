using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalWebSite.Models
{
    public class Commission
    {
        [Key]
        public int CommissionId { get; set; }

        [Required]
        public int TransactionId { get; set; }

        [Required]
        public int OwnerId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        [Column(TypeName = "decimal(5, 2)")]
        public decimal CommissionPercentage { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal CommissionAmount { get; set; }

        public bool IsPaid { get; set; } = false;

        public DateTime? PaidAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        // Navigation properties
        public virtual Sale? Sale { get; set; }
        public virtual OwnerProfile? Owner { get; set; }
        public virtual Company? Company { get; set; }
    }
}