using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MosqueWebApp.Models
{
    public class Equipment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MosqueId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string? ArabicName { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty; // Audio, Lighting, Furniture, HVAC, Security, etc.

        [StringLength(100)]
        public string? Brand { get; set; }

        [StringLength(100)]
        public string? Model { get; set; }

        [StringLength(100)]
        public string? SerialNumber { get; set; }

        public DateTime? PurchaseDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PurchasePrice { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "MAD";

        [StringLength(100)]
        public string? Supplier { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Active, Maintenance, Broken, Retired

        [StringLength(200)]
        public string? Location { get; set; } // Where in the mosque

        public DateTime? LastMaintenanceDate { get; set; }

        public DateTime? NextMaintenanceDate { get; set; }

        [StringLength(100)]
        public string? MaintenanceCompany { get; set; }

        [StringLength(20)]
        public string? MaintenanceContact { get; set; }

        public int? WarrantyMonths { get; set; }

        public DateTime? WarrantyExpiryDate { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [StringLength(200)]
        public string? ImageUrl { get; set; }

        [StringLength(500)]
        public string? DocumentUrl { get; set; } // Manual, warranty, etc.

        public bool RequiresRegularMaintenance { get; set; } = false;

        public int? MaintenanceIntervalMonths { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }

        // Navigation properties
        [ForeignKey("MosqueId")]
        public virtual Mosque Mosque { get; set; } = null!;

        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

        // Helper properties
        [NotMapped]
        public bool IsUnderWarranty => WarrantyExpiryDate.HasValue && WarrantyExpiryDate > DateTime.Now;

        [NotMapped]
        public bool NeedsMaintenance => NextMaintenanceDate.HasValue && NextMaintenanceDate <= DateTime.Now;

        [NotMapped]
        public int AgeInMonths => PurchaseDate.HasValue ?
            (int)((DateTime.Now - PurchaseDate.Value).TotalDays / 30.44) : 0;

        [NotMapped]
        public string FormattedPrice => PurchasePrice.HasValue ? $"{PurchasePrice:N2} {Currency}" : "N/A";
    }

    public class MaintenanceRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RequestType { get; set; } = "Repair"; // Repair, Maintenance, Replacement, Installation

        [StringLength(50)]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical

        [StringLength(50)]
        public string Status { get; set; } = "Submitted"; // Submitted, Approved, InProgress, Completed, Rejected

        public string? RequestedBy { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public DateTime? ApprovedDate { get; set; }

        public string? ApprovedBy { get; set; }

        public DateTime? CompletedDate { get; set; }

        public string? CompletedBy { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? EstimatedCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ActualCost { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "MAD";

        [StringLength(100)]
        public string? ServiceProvider { get; set; }

        [StringLength(20)]
        public string? ServiceProviderContact { get; set; }

        [StringLength(2000)]
        public string? WorkPerformed { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        [StringLength(500)]
        public string? ImageUrls { get; set; } // Comma-separated URLs

        [StringLength(500)]
        public string? DocumentUrls { get; set; } // Receipts, reports, etc.

        public DateTime? ScheduledDate { get; set; }

        public bool RequiresApproval { get; set; } = true;

        // Navigation properties
        [ForeignKey("EquipmentId")]
        public virtual Equipment Equipment { get; set; } = null!;

        // Helper properties
        [NotMapped]
        public bool IsOverdue => ScheduledDate.HasValue && ScheduledDate < DateTime.Now && Status != "Completed";

        [NotMapped]
        public TimeSpan? TimeSinceRequest => DateTime.Now - RequestDate;

        [NotMapped]
        public string FormattedEstimatedCost => EstimatedCost.HasValue ? $"{EstimatedCost:N2} {Currency}" : "TBD";

        [NotMapped]
        public string FormattedActualCost => ActualCost.HasValue ? $"{ActualCost:N2} {Currency}" : "N/A";
    }
}