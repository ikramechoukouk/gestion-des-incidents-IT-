using GestionIncidents.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace GestionIncidents.DTOs.Incidents
{
    public class IncidentDetailsDto
    {
        public int Id { get; set; }
        public string ? Titre { get; set; }
        public required string Description { get; set; }
        public required  string Type { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public IncidentStatus Statut { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public required Priorite Priorite { get; set; }

        public required string Rapport { get; set; }
        public DateTime DateCreation { get; set; }
        public UserSummaryDto? AffecteA { get; set; }

        public UserSummaryDto? AffectePar { get; set; }

     public required UserSummaryDto CreePar { get; set; }
public required UserSummaryDto PourUtilisateur { get; set; }


    }
}