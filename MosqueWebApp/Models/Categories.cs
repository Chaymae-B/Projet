using System.ComponentModel.DataAnnotations;
using WebMosque.Models;

namespace MosqueWebApp.Models
{
    public class DonationCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ArabicName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ArabicDescription { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; } = 0;

        [StringLength(50)]
        public string? IconClass { get; set; }

        [StringLength(7)]
        public string? ColorCode { get; set; } // Hex color

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }

    public class EventCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ArabicName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ArabicDescription { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; } = 0;

        [StringLength(50)]
        public string? IconClass { get; set; }

        [StringLength(7)]
        public string? ColorCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
    }

    public class ContentCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ArabicName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ArabicDescription { get; set; }

        public int? ParentCategoryId { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; } = 0;

        [StringLength(50)]
        public string? IconClass { get; set; }

        [StringLength(7)]
        public string? ColorCode { get; set; }

        [StringLength(200)]
        public string? Slug { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ContentCategory? ParentCategory { get; set; }
        public virtual ICollection<ContentCategory> SubCategories { get; set; } = new List<ContentCategory>();
        public virtual ICollection<SpiritualContent> Contents { get; set; } = new List<SpiritualContent>();
    }

    public class MosqueService
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MosqueId { get; set; }

        [Required]
        [StringLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ArabicServiceName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ArabicDescription { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(100)]
        public string? Schedule { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [StringLength(20)]
        public string? ContactPhone { get; set; }

        [StringLength(100)]
        public string? ContactEmail { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Mosque Mosque { get; set; } = null!;
    }
}
