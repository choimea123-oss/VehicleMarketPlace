using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalWebSite.Models
{
    public class AddOn
    {
        [Key]
        public int AddOnId { get; set; }

        [Required]
        public int OwnerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(1024)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual OwnerProfile? Owner { get; set; }
    }
}
