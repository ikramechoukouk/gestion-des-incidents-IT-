
using System.Collections.Generic;

namespace GestionIncidents.DTOs
{
    public class SatisfactionStatsViewModel
    {
        public double AverageSatisfaction { get; set; }
        public int TotalRatedIncidents { get; set; }
        public List<TechnicianSatisfactionDto> TechniciansStats { get; set; } = new();
    }

    public class TechnicianSatisfactionDto
    {
        public string TechnicianName { get; set; } = "";
        public int RatedIncidentsCount { get; set; }
        public double AverageScore { get; set; }
    }
}