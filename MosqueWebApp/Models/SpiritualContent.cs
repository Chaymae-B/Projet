using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MosqueWebApp.Models
{
    public class SpiritualContent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(300)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        public string? ArabicTitle { get; set; }

        [StringLength(500)]
        public string? Summary { get; set; }

        [StringLength(500)]
        public string? ArabicSummary { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public string? ArabicContent { get; set; }

        [Required]
        [StringLength(50)]
        public string ContentType { get; set; } = "Article"; // Article, Sermon, Video, Audio, Document

        [StringLength(50)]
        public string Status { get; set; } = "Draft"; // Draft, Published, Archived

        public bool IsFeatured { get; set; } = false;

        public int ViewCount { get; set; } = 0;

        public int LikeCount { get; set; } = 0;

        public int ShareCount { get; set; } = 0;

        [StringLength(500)]
        public string? Tags { get; set; } // Comma-separated tags

        [StringLength(200)]
        public string? ThumbnailUrl { get; set; }

        // Author information
        public string? AuthorId { get; set; }

        [StringLength(100)]
        public string? AuthorName { get; set; }

        [StringLength(100)]
        public string? AuthorTitle { get; set; } // Imam, Sheikh, etc.

        // Mosque association
        public int? MosqueId { get; set; }

        // Media files
        [StringLength(500)]
        public string? AudioUrl { get; set; }

        [StringLength(500)]
        public string? VideoUrl { get; set; }

        [StringLength(500)]
        public string? DocumentUrl { get; set; }

        public int? DurationMinutes { get; set; } // For audio/video content

        [StringLength(50)]
        public string? AudioFormat { get; set; } // MP3, WAV, etc.

        [StringLength(50)]
        public string? VideoFormat { get; set; } // MP4, AVI, etc.

        public long? FileSizeBytes { get; set; }

        // Categorization
        public int? CategoryId { get; set; }

        [StringLength(100)]
        public string? SubCategory { get; set; }

        [StringLength(50)]
        public string? Difficulty { get; set; } // Beginner, Intermediate, Advanced

        [StringLength(50)]
        public string? AudienceType { get; set; } // General, Youth, Women, Men, Children

        // Publication details
        public DateTime? PublishedAt { get; set; }

        public DateTime? ScheduledPublishAt { get; set; }

        public bool AllowComments { get; set; } = true;

        public bool RequiresApproval { get; set; } = false;

        // SEO and metadata
        [StringLength(200)]
        public string? MetaDescription { get; set; }

        [StringLength(500)]
        public string? MetaKeywords { get; set; }

        [StringLength(200)]
        public string? Slug { get; set; }

        // Versioning
        public int Version { get; set; } = 1;

        public int? ParentContentId { get; set; } // For content versions

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }

        // Navigation properties
        [ForeignKey("AuthorId")]
        public virtual ApplicationUser? Author { get; set; }

        [ForeignKey("MosqueId")]
        public virtual Mosque? Mosque { get; set; }

        [ForeignKey("CategoryId")]
        public virtual ContentCategory? Category { get; set; }

        [ForeignKey("ParentContentId")]
        public virtual SpiritualContent? ParentContent { get; set; }

        public virtual ICollection<SpiritualContent> ChildVersions { get; set; } = new List<SpiritualContent>();

        public virtual ICollection<ContentComment> Comments { get; set; } = new List<ContentComment>();

        public virtual ICollection<ContentLike> Likes { get; set; } = new List<ContentLike>();

        // Helper properties
        [NotMapped]
        public bool IsPublished => Status == "Published" && PublishedAt.HasValue && PublishedAt <= DateTime.Now;

        [NotMapped]
        public bool IsScheduled => Status == "Published" && ScheduledPublishAt.HasValue && ScheduledPublishAt > DateTime.Now;

        [NotMapped]
        public string FormattedDuration
        {
            get
            {
                if (!DurationMinutes.HasValue) return "";
                var hours = DurationMinutes.Value / 60;
                var minutes = DurationMinutes.Value % 60;
                return hours > 0 ? $"{hours}h {minutes}min" : $"{minutes}min";
            }
        }

        [NotMapped]
        public string FormattedFileSize
        {
            get
            {
                if (!FileSizeBytes.HasValue) return "";
                var bytes = FileSizeBytes.Value;
                if (bytes >= 1073741824) return $"{bytes / 1073741824.0:F1} GB";
                if (bytes >= 1048576) return $"{bytes / 1048576.0:F1} MB";
                if (bytes >= 1024) return $"{bytes / 1024.0:F1} KB";
                return $"{bytes} bytes";
            }
        }

        [NotMapped]
        public bool HasMediaContent => !string.IsNullOrEmpty(AudioUrl) || !string.IsNullOrEmpty(VideoUrl) || !string.IsNullOrEmpty(DocumentUrl);
    }
}
