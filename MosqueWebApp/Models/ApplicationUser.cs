using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MosqueWebApp.Models;


namespace MosqueWebApp.Models
{ }
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Region { get; set; }

        [StringLength(10)]
        public string? PostalCode { get; set; }

        public DateTime DateOfBirth { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }

        [StringLength(10)]
        public string PreferredLanguage { get; set; } = "fr";

        public bool ReceiveNotifications { get; set; } = true;

        public bool ReceivePrayerTimeNotifications { get; set; } = true;

        public bool ReceiveEventNotifications { get; set; } = true;

        // Propriétés de navigation
        public virtual UserProfile? Profile { get; set; }
        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
        public virtual ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();
        public virtual ICollection<MosqueAdmin> MosqueAdministrations { get; set; } = new List<MosqueAdmin>();
        public virtual ICollection<SpiritualContent> AuthoredContent { get; set; } = new List<SpiritualContent>();
    }

