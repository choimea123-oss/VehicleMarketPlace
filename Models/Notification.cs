using System.ComponentModel.DataAnnotations;

namespace FinalWebSite.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public int RecipientId { get; set; }

        [Required]
        [StringLength(50)]
        public string RecipientType { get; set; } = string.Empty; // Admin, Owner, Customer

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        [StringLength(50)]
        public string Type { get; set; } = "Info"; // Info, Warning, Success, Error

        [StringLength(100)]
        public string? Title { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReadAt { get; set; }

        [StringLength(200)]
        public string? ActionUrl { get; set; }
    }
}
