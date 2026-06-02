using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GestionIncidents.Enums;
using GestionIncidents.Models;

namespace GestionIncidents.DTOs
{
    public class IncidentFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le type d'incident est requis")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez sélectionner un utilisateur.")]
        [Display(Name = "Incident pour l'utilisateur")]
        public int PourUtilisateurId { get; set; }

        [Required(ErrorMessage = "Veuillez assigner un technicien.")]
        [Display(Name = "Assigner au technicien")]
        public int AffecteAId { get; set; }

        [Display(Name = "Priorité")]
        public Priorite Priorite { get; set; }

        [Display(Name = "Statut")]
        public IncidentStatus Statut { get; set; }
        
     
        public IEnumerable<SelectListItem> UtilisateursList { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> TechniciensList { get; set; } = new List<SelectListItem>();

        public Utilisateur? UtilisateurConcerne { get; set; }
        public UserDetailsDto? TechnicienSuggere { get; set; }
    }
}