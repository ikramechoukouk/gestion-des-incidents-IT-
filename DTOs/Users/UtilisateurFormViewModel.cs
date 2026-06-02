using GestionIncidents.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestionIncidents.DTOs
{
    public class UtilisateurFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        public string Nom { get; set; } = string.Empty; // Ajout de la valeur par défaut

        [Required(ErrorMessage = "Le prénom est requis")]
        public string Prenom { get; set; } = string.Empty; // Ajout de la valeur par défaut

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty; // Ajout de la valeur par défaut

        [DataType(DataType.Password)]
        public string? MotDePasse { get; set; }

        public string? Service { get; set; }
        
        [Display(Name = "Numéro de Bureau")]
        public string? NumeroBureau { get; set; }

        public StatutCompte Statut { get; set; }
    }
}