using GestionIncidents.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestionIncidents.DTOs
{
    public class UpdateUserDto
    {
        [Required]
        public string Nom { get; set; } = string.Empty;
        [Required]
        public string Prenom { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public StatutCompte Statut { get; set; }
        public string? Specialite { get; set; }
        public string? Service { get; set; }
        public string? NumeroBureau { get; set; }
    }
}