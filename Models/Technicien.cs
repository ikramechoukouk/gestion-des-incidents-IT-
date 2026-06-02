namespace GestionIncidents.Models{

    public class Technicien : BaseUser
    {
        public string? Specialite { get; set; }
        public DateTime? DateIntegration { get; set; }
        public virtual ICollection<Incident> IncidentsAttribues { get; set; } = new List<Incident>();
    }
}