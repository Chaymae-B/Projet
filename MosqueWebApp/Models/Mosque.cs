using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace MosqueWebApp.Models
{
    public class Mosque
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string? ArabicName { get; set; }

        [Required]
        [StringLength(300)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Region { get; set; } = string.Empty;

        [StringLength(10)]
        public string? PostalCode { get; set; }

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Website { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public int Capacity { get; set; } = 0;

        public bool HasParkingSpace { get; set; } = false;

        public bool IsWheelchairAccessible { get; set; } = false;

        public bool HasWomenSection { get; set; } = true;

        public bool HasAblutionFacilities { get; set; } = true;

        public bool HasEducationalFacilities { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public DateTime EstablishedDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Active, UnderConstruction, Maintenance, Closed

        [StringLength(200)]
        public string? ImageUrl { get; set; }

        // Prayer time settings
        [StringLength(50)]
        public string PrayerCalculationMethod { get; set; } = "MWL";

        public int TimezoneOffset { get; set; } = 0; // minutes from UTC

        public int FajrAdjustment { get; set; } = 0;
        public int DhuhrAdjustment { get; set; } = 0;
        public int AsrAdjustment { get; set; } = 0;
        public int MaghribAdjustment { get; set; } = 0;
        public int IshaAdjustment { get; set; } = 0;

        // Navigation properties
        public virtual ICollection<PrayerTime> PrayerTimes { get; set; } = new List<PrayerTime>();
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
        public virtual ICollection<MosqueAdmin> Administrators { get; set; } = new List<MosqueAdmin>();
        public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
        public virtual ICollection<SpiritualContent> SpiritualContent { get; set; } = new List<SpiritualContent>();
        public virtual ICollection<MosqueService> Services { get; set; } = new List<MosqueService>();
    }
}