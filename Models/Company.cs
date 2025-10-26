using System.ComponentModel.DataAnnotations;

namespace FinalWebSite.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Range(0, 100)]
        public decimal CommissionPercentage { get; set; } = 2.0m;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<OwnerProfile> Owners { get; set; } = new List<OwnerProfile>();
        public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
        public virtual ICollection<Commission> Commissions { get; set; } = new List<Commission>();
    }
}
