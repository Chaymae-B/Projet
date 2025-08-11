using Microsoft.AspNetCore.Mvc;
using MosqueWebApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MosqueWebApp.Controllers
{
    public class FileUploadController : Controller
    {
        private readonly EmailService _emailService;

        // Injection de dépendance pour EmailService
        public FileUploadController(EmailService emailService)
        {
            _emailService = emailService;
        }

        // GET: FileUpload
        public IActionResult Index()
        {
            var uploadedFiles = GetUploadedFiles();
            return View(uploadedFiles);
        }

        // POST: FileUpload/Upload
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file, string category)
        {
            if (file != null && file.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Path.GetFileName(file.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // NOUVEAU : Envoi automatique d'email de confirmation
                    try
                    {
                        var emailParameters = new Dictionary<string, string>
                        {
                            {"FileName", fileName},
                            {"Category", category ?? "General"},
                            {"UploadDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm")},
                            {"FileSize", FormatFileSize(file.Length)},
                            {"UploaderName", "Current User"} // Remplacez par le nom de l'utilisateur connecté
                        };

                        await _emailService.SendTemplateEmailAsync(
                            "user@example.com", // Remplacez par l'email de l'utilisateur connecté
                            EmailTemplate.FileUpload,
                            emailParameters
                        );

                        ViewBag.Message = "File uploaded successfully!";
                        ViewBag.Details = "A confirmation email has been sent to your email address.";
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Message = "File uploaded successfully!";
                        ViewBag.Details = "However, the confirmation email could not be sent. Error: " + ex.Message;
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Upload failed: " + ex.Message;
                }
            }
            else
            {
                ViewBag.Error = "Please select a file to upload.";
            }

            var uploadedFiles = GetUploadedFiles();
            return View("Index", uploadedFiles);
        }

        // GET: FileUpload/Delete
        public IActionResult Delete(string fileName)
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    ViewBag.Message = "File deleted successfully!";
                }
                else
                {
                    ViewBag.Error = "File not found.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Delete failed: " + ex.Message;
            }

            var uploadedFiles = GetUploadedFiles();
            return View("Index", uploadedFiles);
        }

        private List<UploadedFileInfo> GetUploadedFiles()
        {
            var files = new List<UploadedFileInfo>();
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (Directory.Exists(uploadsFolder))
            {
                var fileInfos = new DirectoryInfo(uploadsFolder).GetFiles();
                foreach (var fileInfo in fileInfos)
                {
                    files.Add(new UploadedFileInfo
                    {
                        FileName = fileInfo.Name,
                        FileSize = FormatFileSize(fileInfo.Length), // Correction : utiliser string au lieu de long
                        UploadDate = fileInfo.CreationTime,
                        Category = "General"
                    });
                }
            }

            return files.OrderByDescending(f => f.UploadDate).ToList();
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            if (bytes < 1024 * 1024) return Math.Round((double)bytes / 1024, 2) + " KB";
            return Math.Round((double)bytes / (1024 * 1024), 2) + " MB";
        }
    }
}