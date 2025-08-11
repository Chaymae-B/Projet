using System.ComponentModel.DataAnnotations;

namespace MosqueWebApp.Models
{
    public class TwoFactorStatusViewModel
    {
        public bool IsEnabled { get; set; }
        public string? SecretKey { get; set; }
    }

    public class TwoFactorSetupViewModel
    {
        public string? SecretKey { get; set; }
        public string? QrCodeUrl { get; set; }
        public string? ManualEntryKey { get; set; }

        [Required(ErrorMessage = "Verification code is required")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Verification code must be 6 digits")]
        [Display(Name = "Verification Code")]
        public string? VerificationCode { get; set; }
    }

    public class EnableTwoFactorViewModel
    {
        public string QrCodeImageUrl { get; set; }
        public string? ManualEntryKey { get; set; }

        [Required(ErrorMessage = "Verification code is required")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Verification code must be 6 digits")]
        [Display(Name = "Verification Code")]
        public string? VerificationCode { get; set; }
    }

    public class VerifyTwoFactorViewModel
    {
        [Required(ErrorMessage = "Authentication code is required")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Code must be 6 digits")]
        [Display(Name = "Authentication Code")]
        public string? Code { get; set; }

        [Display(Name = "Remember this device")]
        public bool RememberDevice { get; set; }
    }

    public class DisableTwoFactorViewModel
    {
        [Required(ErrorMessage = "Current password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Current Password")]
        public string? CurrentPassword { get; set; }
    }
}