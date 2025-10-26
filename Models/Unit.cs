using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalWebSite.Models
{
    public class Unit
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string VehicleName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Variant { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal? DiscountPercentage { get; set; }

        [StringLength(20)]
        public string DiscountType { get; set; } = "None"; // None | Percentage | Loyalty

        [Column(TypeName = "decimal(18, 2)")]
        public decimal FinalPrice { get; set; }

        [Required]
        public int StockLevel { get; set; } = 1;

        [StringLength(2000)]
        public string? Description { get; set; }

        public int Year { get; set; }

        public int? Mileage { get; set; }

        [StringLength(50)]
        public string? FuelType { get; set; } // Gasoline, Diesel, Electric, Hybrid

        [StringLength(50)]
        public string? Transmission { get; set; } // Manual, Automatic, CVT

        [StringLength(50)]
        public string? Color { get; set; }

        [StringLength(50)]
        public string? EngineSize { get; set; }

        public int? Horsepower { get; set; }

        public int? SeatingCapacity { get; set; }

        [Required]
        [StringLength(100)]
        public string ChassisNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string EngineNumber { get; set; } = string.Empty;

        public bool VisibleToCustomers { get; set; } = true;

        public bool IsHidden { get; set; } = false;

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int OwnerId { get; set; }

        // Store up to 10 image URLs as JSON array or comma-separated
        [StringLength(4000)]
        public string? ImageUrls { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        // Navigation properties
        public virtual Company? Company { get; set; }
        public virtual OwnerProfile? Owner { get; set; }
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
        public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
    }
}
