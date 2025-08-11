using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MosqueWebApp.Models
{
    public class UserProfile
    {
        [Key]
        public string UserId { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Biography { get; set; }

        [StringLength(200)]
        public string? ProfileImageUrl { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        [StringLength(100)]
        public string? PreferredMosque { get; set; }

        public int NotificationRadius { get; set; } = 10; // km

        public bool ShowProfilePublicly { get; set; } = false;

        public bool AllowDirectMessages { get; set; } = true;

        [StringLength(50)]
        public string PrayerCalculationMethod { get; set; } = "MWL";

        public int FajrAdjustment { get; set; } = 0; // minutes
        public int DhuhrAdjustment { get; set; } = 0;
        public int AsrAdjustment { get; set; } = 0;
        public int MaghribAdjustment { get; set; } = 0;
        public int IshaAdjustment { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;
    }
}
