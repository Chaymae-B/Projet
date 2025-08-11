using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MosqueWebApp.Models
{
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; } // Nullable for anonymous donations

        [Required]
        public int MosqueId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(3)]
        public string Currency { get; set; } = "MAD";

        [Required]
        [StringLength(50)]
        public string DonationType { get; set; } = "General"; // General, Zakat, Sadaqah, Maintenance, Education

        [StringLength(500)]
        public string? Message { get; set; }

        public bool IsAnonymous { get; set; } = false;

        public bool IsRecurring { get; set; } = false;

        [StringLength(20)]
        public string? RecurrencePattern { get; set; } // Monthly, Yearly

        public DateTime? NextRecurrenceDate { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = "CreditCard"; // CreditCard, PayPal, BankTransfer, Cash

        [StringLength(100)]
        public string? TransactionId { get; set; }

        [StringLength(50)]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Completed, Failed, Refunded

        public DateTime? PaymentDate { get; set; }

        [StringLength(500)]
        public string? PaymentNotes { get; set; }

        // Donor information for anonymous donations
        [StringLength(100)]
        public string? DonorName { get; set; }

        [StringLength(100)]
        public string? DonorEmail { get; set; }

        [StringLength(20)]
        public string? DonorPhone { get; set; }

        // Tax receipt information
        public bool TaxReceiptRequested { get; set; } = false;

        [StringLength(200)]
        public string? TaxReceiptAddress { get; set; }

        [StringLength(100)]
        public string? TaxReceiptNumber { get; set; }

        public DateTime? TaxReceiptIssuedDate { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string CreatedBy { get; set; } = "System";

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        [ForeignKey("MosqueId")]
        public virtual Mosque Mosque { get; set; } = null!;

        public virtual DonationCategory? Category { get; set; }

        // Helper properties
        [NotMapped]
        public string DisplayName => IsAnonymous ? "Anonymous Donor" : (User?.FirstName + " " + User?.LastName ?? DonorName ?? "Unknown");

        [NotMapped]
        public string FormattedAmount => $"{Amount:N2} {Currency}";

        [NotMapped]
        public bool IsProcessed => PaymentStatus == "Completed";
    }
}