// Fichier: /interfaces/ISuggestionService.cs
using GestionIncidents.DTOs;
using GestionIncidents.Models;
using System.Threading.Tasks;

namespace GestionIncidents.interfaces
{
    public interface ISuggestionService
    {
        Task<UserDetailsDto?> GetSuggestedTechnicianAsync(Incident incident);
    }
}