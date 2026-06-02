using GestionIncidents.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionIncidents.DTOs
{
    public class RegisterDto
    {
        public required string Nom { get; set; }
        public required string Prenom { get; set; }
        public required string Email { get; set; }
        public required string MotDePasse { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
         public required UserRole Role { get; set; }
      
        public string? Service { get; set; }
        public string? NumeroBureau { get; set; }
        public string? Specialite { get; set; }
    }

   
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; } 
        [Required]
        public required string MotDePasse { get; set; } 
    }
    public class UserSummaryDto
    {
        public int Id { get; set; }
        public required string NomComplet { get; set; } 
        public required string Email { get; set; } 
    }
}