using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebMosque.Models;

namespace MosqueWebApp.Models
{
    public class EventRegistration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string Status { get; set; } = "Registered"; // Registered, Waitlisted, Attended, NoShow, Cancelled

        [StringLength(500)]
        public string? Notes { get; set; }

        public bool IsWaitlisted { get; set; } = false;

        public int? WaitlistPosition { get; set; }

        public DateTime? AttendanceCheckedAt { get; set; }

        public string? CheckedInBy { get; set; }

        [StringLength(500)]
        public string? SpecialRequirements { get; set; }

        public bool RequiresTransportation { get; set; } = false;

        public bool RequiresMeals { get; set; } = false;

        public bool RequiresAccommodation { get; set; } = false;

        // Emergency contact
        [StringLength(100)]
        public string? EmergencyContactName { get; set; }

        [StringLength(20)]
        public string? EmergencyContactPhone { get; set; }

        // Payment information (if event has fees)
        [Column(TypeName = "decimal(18,2)")]
        public decimal? AmountPaid { get; set; }

        [StringLength(50)]
        public string? PaymentStatus { get; set; } // Pending, Paid, Refunded

        [StringLength(100)]
        public string? PaymentTransactionId { get; set; }

        public DateTime? PaymentDate { get; set; }

        // Notification preferences
        public bool ReceiveReminders { get; set; } = true;

        public bool ReceiveUpdates { get; set; } = true;

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("EventId")]
        public virtual Event Event { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;

        // Helper properties
        [NotMapped]
        public bool IsActive => Status == "Registered" && !IsWaitlisted;

        [NotMapped]
        public bool HasAttended => Status == "Attended";

        [NotMapped]
        public bool CanCancel => Status == "Registered" && Event.StartDateTime > DateTime.Now.AddHours(24);
    }
}