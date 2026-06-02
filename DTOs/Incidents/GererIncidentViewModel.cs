using GestionIncidents.Models;
using System.ComponentModel.DataAnnotations;

namespace GestionIncidents.DTOs
{
    public class GererIncidentViewModel
    {
       
        public int IncidentId { get; set; }

        [Required(ErrorMessage = "Le rapport de résolution est obligatoire.")]
        [Display(Name = "Rapport de résolution")]
        [DataType(DataType.MultilineText)]
        public string Rapport { get; set; } = "";
   
        public Incident? IncidentDetails { get; set; } 
    }
}