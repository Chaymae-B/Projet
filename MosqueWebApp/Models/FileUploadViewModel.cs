using System.ComponentModel.DataAnnotations;

namespace MosqueWebApp.Models
{
    public class FileUploadViewModel
    {
        [Required(ErrorMessage = "Please select a file")]
        [Display(Name = "Select File")]
        public IFormFile File { get; set; }

        [Required(ErrorMessage = "File category is required")]
        [Display(Name = "File Category")]
        public string Category { get; set; }

        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Uploader name is required")]
        [Display(Name = "Uploader Name")]
        public string UploaderName { get; set; }
    }

    public class UploadedFileInfo
    {
        public string? FileName { get; set; }
        public string? FileSize { get; set; } // String pour afficher "1.2 MB", "500 KB", etc.
        public DateTime UploadDate { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? UploaderName { get; set; }
        public string? FilePath { get; set; }
        public long Length { get; set; } // Taille en bytes pour les calculs
    }

}
