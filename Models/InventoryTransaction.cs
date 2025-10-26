using System.ComponentModel.DataAnnotations;

namespace FinalWebSite.Models
{
    public class InventoryTransaction
    {
        public int Id { get; set; }

        [Required]
        public int UnitId { get; set; }

        [Required]
        [StringLength(50)]
        public string ChangeType { get; set; } = string.Empty; // Added, Sold, Adjusted, Returned

        [Required]
        public int QuantityChanged { get; set; }

        public int PreviousStock { get; set; }

        public int NewStock { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        public int? PerformedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Unit? Unit { get; set; }
    }
}
