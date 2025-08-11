using System;
using System.Security.Cryptography;
using System.Text;

namespace MosqueWebApp.Models
{
    public class TwoFactorService
    {
        public string GenerateSecretKey()
        {
            var key = new byte[20];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(key);
            }
            return Convert.ToBase64String(key);
        }

        public string GenerateQrCodeUrl(string appName, string userEmail, string secretKey)
        {
            var encodedAppName = Uri.EscapeDataString(appName);
            var encodedUserEmail = Uri.EscapeDataString(userEmail);
            var encodedSecretKey = Uri.EscapeDataString(secretKey);

            return $"otpauth://totp/{encodedAppName}:{encodedUserEmail}?secret={encodedSecretKey}&issuer={encodedAppName}";
        }

        public string FormatSecretKey(string secretKey)
        {
            // Format the secret key for manual entry (groups of 4 characters)
            var formatted = new StringBuilder();
            for (int i = 0; i < secretKey.Length; i += 4)
            {
                if (i > 0) formatted.Append(" ");
                formatted.Append(secretKey.Substring(i, Math.Min(4, secretKey.Length - i)));
            }
            return formatted.ToString();
        }

        public bool VerifyCode(string secretKey, string code)
        {
            // For demo purposes, we'll simulate verification
            // In a real application, you would use a proper TOTP library
            if (string.IsNullOrEmpty(code) || code.Length != 6)
                return false;

            // Simple validation for demo - accept codes that are numeric
            return int.TryParse(code, out _);
        }
    }
}