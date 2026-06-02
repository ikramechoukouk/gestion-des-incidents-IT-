using GestionIncidents.Models;
using System.Collections.Generic;

namespace GestionIncidents.DTOs
{
    public class DashboardViewModel
    {
        public int TotalIncidents { get; set; }
        public int IncidentsFermes { get; set; }
        public int IncidentsOuverts { get; set; }
      
        public List<Incident> IncidentsRecents { get; set; } = new List<Incident>();
    }
}