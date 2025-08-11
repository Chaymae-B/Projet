using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebMosque.Models;

namespace MosqueWebApp.Models
{
    public class ContentComment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContentId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Comment { get; set; } = string.Empty;

        public int? ParentCommentId { get; set; } // For replies

        public bool IsApproved { get; set; } = false;

        public bool IsReported { get; set; } = false;

        public int ReportCount { get; set; } = 0;

        [StringLength(500)]
        public string? ReportReasons { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string? ModeratedBy { get; set; }

        public DateTime? ModeratedAt { get; set; }

        [StringLength(500)]
        public string? ModerationNotes { get; set; }

        // Navigation properties
        [ForeignKey("ContentId")]
        public virtual SpiritualContent Content { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;

        [ForeignKey("ParentCommentId")]
        public virtual ContentComment? ParentComment { get; set; }

        public virtual ICollection<ContentComment> Replies { get; set; } = new List<ContentComment>();

        public virtual ICollection<CommentLike> Likes { get; set; } = new List<CommentLike>();

        // Helper properties
        [NotMapped]
        public bool IsReply => ParentCommentId.HasValue;

        [NotMapped]
        public int LikeCount => Likes.Count;

        [NotMapped]
        public int ReplyCount => Replies.Count;

        [NotMapped]
        public bool IsVisible => IsApproved && !IsDeleted;
    }

    public class ContentLike
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContentId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("ContentId")]
        public virtual SpiritualContent Content { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;
    }

    public class CommentLike
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CommentId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("CommentId")]
        public virtual ContentComment Comment { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;
    }

    public class ContentView
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContentId { get; set; }

        public string? UserId { get; set; } // Nullable for anonymous views

        [StringLength(45)]
        public string? IpAddress { get; set; }

        [StringLength(500)]
        public string? UserAgent { get; set; }

        [StringLength(200)]
        public string? Referrer { get; set; }

        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

        public int? ViewDurationSeconds { get; set; }

        public bool IsUniqueView { get; set; } = true;

        // Navigation properties
        [ForeignKey("ContentId")]
        public virtual SpiritualContent Content { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
    }

    public class ContentShare
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContentId { get; set; }

        public string? UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Platform { get; set; } = string.Empty; // Facebook, Twitter, WhatsApp, Email, etc.

        [StringLength(45)]
        public string? IpAddress { get; set; }

        public DateTime SharedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("ContentId")]
        public virtual SpiritualContent Content { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
    }
}
