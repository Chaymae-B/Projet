using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MosqueWebApp.Models
{
    public class MosqueAdmin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int MosqueId { get; set; }

        [Required]
        [StringLength(50)]
        public string Role { get; set; } = "Admin"; // Admin, Imam, Treasurer, Secretary, Maintenance

        [StringLength(100)]
        public string? Title { get; set; } // Sheikh, Imam, etc.

        public bool IsActive { get; set; } = true;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        public DateTime? EndDate { get; set; }

        [StringLength(500)]
        public string? Responsibilities { get; set; }

        // Permissions
        public bool CanManageContent { get; set; } = false;

        public bool CanManageEvents { get; set; } = false;

        public bool CanManageFinances { get; set; } = false;

        public bool CanManageUsers { get; set; } = false;

        public bool CanManagePrayerTimes { get; set; } = false;

        public bool CanManageEquipment { get; set; } = false;

        public bool CanViewReports { get; set; } = false;

        public bool CanManageSettings { get; set; } = false;

        // Contact information specific to this role
        [StringLength(20)]
        public string? OfficePhone { get; set; }

        [StringLength(100)]
        public string? OfficeEmail { get; set; }

        [StringLength(200)]
        public string? OfficeLocation { get; set; }

        // Schedule information
        [StringLength(500)]
        public string? AvailableHours { get; set; }

        [StringLength(100)]
        public string? OfficeHours { get; set; }

        // Biography and qualifications
        [StringLength(1000)]
        public string? Biography { get; set; }

        [StringLength(500)]
        public string? Qualifications { get; set; }

        [StringLength(500)]
        public string? Specializations { get; set; }

        [StringLength(200)]
        public string? ProfileImageUrl { get; set; }

        // Languages spoken
        [StringLength(200)]
        public string? LanguagesSpoken { get; set; }

        // Appointment information
        public string? AppointedBy { get; set; }

        public DateTime? AppointmentDate { get; set; }

        [StringLength(500)]
        public string? AppointmentNotes { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;

        [ForeignKey("MosqueId")]
        public virtual Mosque Mosque { get; set; } = null!;

        // Helper properties
        [NotMapped]
        public bool IsCurrentlyActive => IsActive && (!EndDate.HasValue || EndDate > DateTime.Now);

        [NotMapped]
        public string DisplayName => User?.FirstName + " " + User?.LastName ?? "Unknown";

        [NotMapped]
        public string FullTitle => !string.IsNullOrEmpty(Title) ? $"{Title} {DisplayName}" : DisplayName;

        [NotMapped]
        public TimeSpan ServiceDuration => (EndDate ?? DateTime.Now) - StartDate;

        [NotMapped]
        public bool HasContentPermissions => CanManageContent || Role == "Imam";

        [NotMapped]
        public bool HasFinancialPermissions => CanManageFinances || Role == "Treasurer";

        [NotMapped]
        public bool HasEventPermissions => CanManageEvents || Role == "Admin" || Role == "Imam";
    }
}