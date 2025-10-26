using System.ComponentModel.DataAnnotations;

namespace FinalWebSite.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string UserType { get; set; } = string.Empty; // Admin, Owner, Customer

        [Required]
        [StringLength(200)]
        public string Action { get; set; } = string.Empty; // Login, Logout, Create, Update, Delete, etc.

        [StringLength(100)]
        public string? EntityType { get; set; } // Unit, Payment, Sale, etc.

        public int? EntityId { get; set; }

        [StringLength(2000)]
        public string? Details { get; set; }

        [StringLength(50)]
        public string? IpAddress { get; set; }

        [StringLength(500)]
        public string? UserAgent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
