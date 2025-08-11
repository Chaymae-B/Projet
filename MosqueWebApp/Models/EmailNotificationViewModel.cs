using System.ComponentModel.DataAnnotations;

namespace MosqueWebApp.Models
{
    public class EmailNotificationViewModel
    {
        [Required(ErrorMessage = "Recipient email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Recipient Email")]
        public string? RecipientEmail { get; set; }

        [Required(ErrorMessage = "Subject is required")]
        [Display(Name = "Email Subject")]
        [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [Display(Name = "Email Message")]
        [StringLength(2000, ErrorMessage = "Message cannot exceed 2000 characters")]
        public string? Message { get; set; }

        [Display(Name = "Email Template")]
        public string? Template { get; set; }

        [Display(Name = "Priority")]
        public EmailPriority Priority { get; set; }
    }

    public class EmailTemplateViewModel
    {
        public string? TemplateName { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public string? Description { get; set; }
    }

    public class EmailHistoryViewModel
    {
        public int Id { get; set; }
        public string? RecipientEmail { get; set; }
        public string? Subject { get; set; }
        public string? Status { get; set; }
        public DateTime SentDate { get; set; }
        public EmailPriority Priority { get; set; }
    }

    public enum EmailPriority
    {
        Low = 1,
        Normal = 2,
        High = 3,
        Urgent = 4
    }

    public enum EmailTemplate
    {
        MaterialRequest,
        FileUpload,
        TwoFactorEnabled,
        TwoFactorDisabled,
        SecurityAlert,
        General
    }
}