using System.ComponentModel.DataAnnotations;

namespace FinalWebSite.Models
{
    public class Customer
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

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public int PurchaseCount { get; set; } = 0; // For loyalty tracking

        [StringLength(20)]
        public string LoyaltyTier { get; set; } = "Bronze"; // Bronze, Silver, Gold, Platinum

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastPurchaseDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
    }
}
