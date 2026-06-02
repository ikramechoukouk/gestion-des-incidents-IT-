using System.ComponentModel.DataAnnotations;
using GestionIncidents.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIncidents.Models
{
    public class Incident
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le type est requis")]
        public string Type { get; set; } = string.Empty;

        public IncidentStatus Statut { get; set; }
        public Priorite Priorite { get; set; }
        public string? Rapport { get; set; }
        public DateTime DateCreation { get; set; }
         public int? Satisfaction { get; set; } 
    
        public int CreeParId { get; set; }
        [ForeignKey("CreeParId")]
        public virtual BaseUser? CreePar { get; set; }

        public int PourUtilisateurId { get; set; }
        [ForeignKey("PourUtilisateurId")]
        public virtual Utilisateur? PourUtilisateur { get; set; }

        public int? AffecteAId { get; set; }
        [ForeignKey("AffecteAId")]
        public virtual Technicien? AffecteA { get; set; }

       
         
    

    }
}