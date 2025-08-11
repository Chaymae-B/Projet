using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MosqueWebApp.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(200)]
        public string? ArabicTitle { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? ArabicDescription { get; set; }

        [Required]
        public int MosqueId { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        public bool IsAllDay { get; set; } = false;

        [StringLength(200)]
        public string? Location { get; set; }

        public int? MaxCapacity { get; set; }

        public int CurrentRegistrations { get; set; } = 0;

        public bool RequiresRegistration { get; set; } = false;

        public bool IsPublic { get; set; } = true;

        public bool IsFeatured { get; set; } = false;

        [StringLength(50)]
        public string EventType { get; set; } = "General"; // General, Prayer, Educational, Community, Ramadan, Eid

        [StringLength(50)]
        public string Status { get; set; } = "Scheduled"; // Scheduled, InProgress, Completed, Cancelled

        [StringLength(200)]
        public string? ImageUrl { get; set; }

        [StringLength(500)]
        public string? ExternalUrl { get; set; }

        // Recurrence settings
        public bool IsRecurring { get; set; } = false;

        [StringLength(50)]
        public string? RecurrencePattern { get; set; } // Daily, Weekly, Monthly, Yearly

        public int? RecurrenceInterval { get; set; } = 1;

        public DateTime? RecurrenceEndDate { get; set; }

        [StringLength(20)]
        public string? RecurrenceDaysOfWeek { get; set; } // "1,3,5" for Mon,Wed,Fri

        // Contact information
        [StringLength(100)]
        public string? ContactName { get; set; }

        [StringLength(100)]
        public string? ContactEmail { get; set; }

        [StringLength(20)]
        public string? ContactPhone { get; set; }

        // Special requirements
        [StringLength(500)]
        public string? SpecialRequirements { get; set; }

        public bool RequiresMaleAttendance { get; set; } = true;

        public bool RequiresFemaleAttendance { get; set; } = true;

        public int? MinimumAge { get; set; }

        public int? MaximumAge { get; set; }

        // Pricing
        [Column(TypeName = "decimal(18,2)")]
        public decimal? RegistrationFee { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "MAD";

        public bool IsFreePaid { get; set; } = true;

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }

        // Navigation properties
        [ForeignKey("MosqueId")]
        public virtual Mosque Mosque { get; set; } = null!;

        public virtual EventCategory? Category { get; set; }

        public virtual ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();

        // Helper properties
        [NotMapped]
        public bool IsUpcoming => StartDateTime > DateTime.Now;

        [NotMapped]
        public bool IsOngoing => DateTime.Now >= StartDateTime && DateTime.Now <= EndDateTime;

        [NotMapped]
        public bool IsPast => EndDateTime < DateTime.Now;

        [NotMapped]
        public bool HasAvailableSpots => !MaxCapacity.HasValue || CurrentRegistrations < MaxCapacity.Value;

        [NotMapped]
        public int AvailableSpots => MaxCapacity.HasValue ? Math.Max(0, MaxCapacity.Value - CurrentRegistrations) : int.MaxValue;

        [NotMapped]
        public TimeSpan Duration => EndDateTime - StartDateTime;

        [NotMapped]
        public string FormattedDuration
        {
            get
            {
                var duration = Duration;
                if (duration.TotalDays >= 1)
                    return $"{(int)duration.TotalDays} day(s)";
                if (duration.TotalHours >= 1)
                    return $"{(int)duration.TotalHours} hour(s)";
                return $"{(int)duration.TotalMinutes} minute(s)";
            }
        }
    }
}
