
using System.Collections.Generic;

namespace GestionIncidents.Services
{
    public class IncidentSolution
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Steps { get; set; } = new List<string>();
        public string? DocumentationUrl { get; set; }
    }
}