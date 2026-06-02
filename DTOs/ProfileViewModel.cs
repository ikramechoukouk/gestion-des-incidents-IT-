
using System.ComponentModel.DataAnnotations;
using GestionIncidents.Enums;

namespace GestionIncidents.DTOs
{
    public class ProfileViewModel
    {
        [Required]
        public string Nom { get; set; } = "";

        [Required]
        public string Prenom { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
        public string? Service { get; set; }
        public string? NumeroBureau { get; set; }

        public string? Specialite { get; set; }

          public UserRole Role { get; set; }
    
      
    }
}