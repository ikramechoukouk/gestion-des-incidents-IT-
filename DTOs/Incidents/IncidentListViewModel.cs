using GestionIncidents.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GestionIncidents.DTOs
{
  
    public class IncidentRowViewModel
    {
        public Incident Incident { get; set; } = new();
        public UserDetailsDto? TechnicienSuggere { get; set; }
    }

   
    public class IncidentListViewModel
    {
        public List<IncidentRowViewModel> Incidents { get; set; } = new List<IncidentRowViewModel>();


        public IEnumerable<SelectListItem> AllTechniciensList { get; set; } = new List<SelectListItem>();

        public AppSettings Settings { get; set; } = new AppSettings();
        public string? TypeFiltre { get; set; } 
          public List<string> AvailableTypes { get; set; } = new List<string>();
    }
}