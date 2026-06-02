using GestionIncidents.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestionIncidents.DTOs.Incidents
{
    public class IncidentCreateDto
    {
        public required string Titre { get; set; }
        public string? Description { get; set; }
        public required string Type { get; set; }
        public required int PourUtilisateurId { get; set; }

        public required Priorite priorite { get; set; }
    }
}
