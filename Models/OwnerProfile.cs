using System.ComponentModel.DataAnnotations;

namespace FinalWebSite.Models
{
    public class OwnerProfile
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public int CompanyId { get; set; }

        [StringLength(500)]
        public string? FbPageLink { get; set; }

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? ProfileImageUrl { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Active, Rejected, Suspended

        public bool IsVerified { get; set; } = false;

        public bool HasAgreedToTerms { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? VerifiedAt { get; set; }

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        // Navigation properties
        public virtual Company? Company { get; set; }
        public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public virtual ICollection<DiscountRule> DiscountRules { get; set; } = new List<DiscountRule>();
        public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
        public virtual ICollection<AddOn> AddOns { get; set; } = new List<AddOn>();
    }
}
