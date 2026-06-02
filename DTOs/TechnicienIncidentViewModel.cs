using GestionIncidents.Models;
using System.ComponentModel.DataAnnotations;

namespace GestionIncidents.DTOs
{
    public class TechnicienIncidentViewModel
    {
        public Incident Incident { get; set; } = new();

        [Display(Name = "Ajouter une note de travail")]
        public string? NouvelleNote { get; set; }
    }
}