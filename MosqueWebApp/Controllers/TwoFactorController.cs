using Microsoft.AspNetCore.Mvc;
using MosqueWebApp.Models;
using System.Text;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace MosqueWebApp.Controllers
{
    public class TwoFactorController : Controller
    {
        private readonly TwoFactorService _twoFactorService;
        private readonly EmailService _emailService;

        // Injection de dépendance pour EmailService
        public TwoFactorController(EmailService emailService)
        {
            _twoFactorService = new TwoFactorService();
            _emailService = emailService;
        }

        // GET: TwoFactor
        public IActionResult Index()
        {
            var isEnabled = HttpContext.Session.GetString("TwoFactorEnabled") == "true";
            var model = new TwoFactorStatusViewModel
            {
                IsEnabled = isEnabled,
                SecretKey = HttpContext.Session.GetString("TwoFactorSecret")
            };
            return View(model);
        }

        // GET: TwoFactor/Enable
        public IActionResult Enable()
        {
            var secretKey = _twoFactorService.GenerateSecretKey();
            var qrCodeUrl = _twoFactorService.GenerateQrCodeUrl("MosqueWebApp", "user@example.com", secretKey);

            var model = new TwoFactorSetupViewModel
            {
                SecretKey = secretKey,
                QrCodeUrl = qrCodeUrl,
                ManualEntryKey = _twoFactorService.FormatSecretKey(secretKey)
            };

            return View(model);
        }

        // POST: TwoFactor/EnableSuccess
        [HttpPost]
        public async Task<IActionResult> EnableSuccess(string secretKey, string verificationCode)
        {
            if (string.IsNullOrEmpty(secretKey) || string.IsNullOrEmpty(verificationCode))
            {
                ViewBag.Error = "Secret key and verification code are required.";
                return View("Enable");
            }

            bool isValid = _twoFactorService.VerifyCode(secretKey, verificationCode);

            if (isValid)
            {
                HttpContext.Session.SetString("TwoFactorEnabled", "true");
                HttpContext.Session.SetString("TwoFactorSecret", secretKey);

                // NOUVEAU : Envoi automatique d'email de confirmation
                try
                {
                    var emailParameters = new Dictionary<string, string>
                    {
                        {"EnabledDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm")},
                        {"DeviceInfo", "Web Browser - " + Request.Headers["User-Agent"].ToString().Substring(0, Math.Min(50, Request.Headers["User-Agent"].ToString().Length))}
                    };

                    await _emailService.SendTemplateEmailAsync(
                        "user@example.com", // Remplacez par l'email de l'utilisateur connecté
                        EmailTemplate.TwoFactorEnabled,
                        emailParameters
                    );

                    ViewBag.Message = "Two-factor authentication has been successfully enabled!";
                    ViewBag.Details = "A confirmation email has been sent to your email address.";
                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Two-factor authentication has been successfully enabled!";
                    ViewBag.Details = "However, the confirmation email could not be sent. Error: " + ex.Message;
                }

                return View();
            }
            else
            {
                ViewBag.Error = "Invalid verification code. Please try again.";
                return View("Enable", new TwoFactorSetupViewModel { SecretKey = secretKey });
            }
        }

        // GET: TwoFactor/Verify
        public IActionResult Verify()
        {
            var isEnabled = HttpContext.Session.GetString("TwoFactorEnabled") == "true";
            if (!isEnabled)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // POST: TwoFactor/Verify
        [HttpPost]
        public IActionResult Verify(string verificationCode)
        {
            var secretKey = HttpContext.Session.GetString("TwoFactorSecret");

            if (string.IsNullOrEmpty(secretKey))
            {
                ViewBag.Error = "2FA is not properly configured.";
                return View();
            }

            bool isValid = _twoFactorService.VerifyCode(secretKey, verificationCode);

            if (isValid)
            {
                ViewBag.Message = "Verification successful!";
                ViewBag.Details = "Your 2FA code is valid.";
            }
            else
            {
                ViewBag.Error = "Invalid verification code. Please try again.";
            }

            return View();
        }

        // GET: TwoFactor/Disable
        public IActionResult Disable()
        {
            var isEnabled = HttpContext.Session.GetString("TwoFactorEnabled") == "true";
            if (!isEnabled)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // POST: TwoFactor/Disable
        [HttpPost]
        public async Task<IActionResult> Disable(string currentPassword)
        {
            // For demo purposes, we'll use a simple password check
            if (currentPassword != "demo123")
            {
                ViewBag.Error = "Invalid password. Please try again.";
                return View();
            }

            HttpContext.Session.Remove("TwoFactorEnabled");
            HttpContext.Session.Remove("TwoFactorSecret");

            // NOUVEAU : Envoi automatique d'email de désactivation
            try
            {
                var emailParameters = new Dictionary<string, string>
                {
                    {"DisabledDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm")},
                    {"DeviceInfo", "Web Browser - " + Request.Headers["User-Agent"].ToString().Substring(0, Math.Min(50, Request.Headers["User-Agent"].ToString().Length))}
                };

                await _emailService.SendTemplateEmailAsync(
                    "user@example.com", // Remplacez par l'email de l'utilisateur connecté
                    EmailTemplate.TwoFactorDisabled,
                    emailParameters
                );

                ViewBag.Message = "Two-factor authentication has been disabled.";
                ViewBag.Details = "A notification email has been sent to your email address.";
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Two-factor authentication has been disabled.";
                ViewBag.Details = "However, the notification email could not be sent. Error: " + ex.Message;
            }

            return View("DisableSuccess");
        }
    }
}