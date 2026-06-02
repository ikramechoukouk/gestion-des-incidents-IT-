using GestionIncidents.Enums;

namespace GestionIncidents.DTOs
{
    public class UserDetailsDto
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public required string Prenom { get; set; }
        public required string Email { get; set; }
        public UserRole Role { get; set; }
       //   public required string Role { get; set; }
        public StatutCompte Statut { get; set; }
        public DateTime DateCreation { get; set; }
        public string? Service { get; set; }
        public string? NumeroBureau { get; set; }
        public string? Specialite { get; set; }
    }
}