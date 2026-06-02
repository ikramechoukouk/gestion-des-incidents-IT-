using GestionIncidents.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestionIncidents.Models
{
    public class AppSettings
    {
        [Key]
        public int Id { get; set; } 

        [Display(Name = "Activer l'affectation automatique ")]
        public bool AutoAssignEnabled { get; set; } = true;

        [Display(Name = "Délai avant affectation (minutes)")]
        public int AutoAssignTimeoutMinutes { get; set; } = 5;

     
    }
}