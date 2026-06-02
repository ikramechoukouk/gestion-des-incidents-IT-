
using GestionIncidents.Data;
using GestionIncidents.DTOs;
using GestionIncidents.Enums;
using GestionIncidents.interfaces;
using GestionIncidents.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GestionIncidents.Services
{
    public class SuggestionService : ISuggestionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;

        public SuggestionService(ApplicationDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task<UserDetailsDto?> GetSuggestedTechnicianAsync(Incident incident)
        {
            if (incident == null || string.IsNullOrEmpty(incident.Type))
            {
                return null;
            }
            var candidatesFromDb = await _context.Users.OfType<Technicien>()
                .Include(t => t.IncidentsAttribues)
                .Where(t => t.Specialite != null && t.Statut == StatutCompte.Actif)
                .ToListAsync();

            var candidates = candidatesFromDb
              .Where(t => t.Specialite!.ToUpper() == incident.Type.ToUpper())
                .ToList();

            if (!candidates.Any())
            {
                return null;
            }

            var bestTechnician = candidates
                .OrderBy(t => t.IncidentsAttribues.Count(i => i.Statut == IncidentStatus.Ouvert || i.Statut == IncidentStatus.EnCours))
                .FirstOrDefault();

            if (bestTechnician == null)
            {
                return null;
            }
            
            return await _userService.GetUserByIdAsync(bestTechnician.Id);
        }
    }
}