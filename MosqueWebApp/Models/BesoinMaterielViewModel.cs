using System.ComponentModel.DataAnnotations;

namespace MosqueWebApp.Models
{
    public class BesoinMaterielViewModel
    {
        [Required(ErrorMessage = "Equipment type is required")]
        [Display(Name = "Equipment Type")]
        public string TypeEquipement { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [Display(Name = "Problem Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        [Display(Name = "Quantity")]
        public int Quantite { get; set; }

        [Required(ErrorMessage = "Contact email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; }
    }
}
