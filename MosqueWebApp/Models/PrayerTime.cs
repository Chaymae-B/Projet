using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MosqueWebApp.Models
{
    public class PrayerTime
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MosqueId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan FajrTime { get; set; }

        [Required]
        public TimeSpan DhuhrTime { get; set; }

        [Required]
        public TimeSpan AsrTime { get; set; }

        [Required]
        public TimeSpan MaghribTime { get; set; }

        [Required]
        public TimeSpan IshaTime { get; set; }

        public TimeSpan? SunriseTime { get; set; }

        public TimeSpan? SunsetTime { get; set; }

        // Hijri date information
        [StringLength(50)]
        public string? HijriDate { get; set; }

        [StringLength(50)]
        public string? HijriMonth { get; set; }

        public int? HijriYear { get; set; }

        // Special prayer times for Ramadan or special occasions
        public TimeSpan? TarawihTime { get; set; }

        public TimeSpan? TahajjudTime { get; set; }

        public bool IsRamadan { get; set; } = false;

        public bool IsSpecialDay { get; set; } = false;

        [StringLength(200)]
        public string? SpecialDayDescription { get; set; }

        // Calculation metadata
        [StringLength(50)]
        public string CalculationMethod { get; set; } = "MWL";

        public bool IsManuallyAdjusted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("MosqueId")]
        public virtual Mosque Mosque { get; set; } = null!;

        // Helper properties for display
        [NotMapped]
        public TimeSpan NextPrayerTime
        {
            get
            {
                var now = DateTime.Now.TimeOfDay;
                var prayers = new[] { FajrTime, DhuhrTime, AsrTime, MaghribTime, IshaTime };
                return prayers.FirstOrDefault(p => p > now);
            }
        }

        [NotMapped]
        public string NextPrayerName
        {
            get
            {
                var now = DateTime.Now.TimeOfDay;
                if (now < FajrTime) return "Fajr";
                if (now < DhuhrTime) return "Dhuhr";
                if (now < AsrTime) return "Asr";
                if (now < MaghribTime) return "Maghrib";
                if (now < IshaTime) return "Isha";
                return "Fajr"; // Next day
            }
        }

        [NotMapped]
        public TimeSpan TimeUntilNextPrayer
        {
            get
            {
                var now = DateTime.Now.TimeOfDay;
                var nextPrayer = NextPrayerTime;
                if (nextPrayer == default(TimeSpan)) // Next day Fajr
                {
                    return TimeSpan.FromDays(1) - now + FajrTime;
                }
                return nextPrayer - now;
            }
        }
    }
}
