using GestionIncidents.Data;
using GestionIncidents.DTOs;
using GestionIncidents.Enums;
using GestionIncidents.interfaces;
using GestionIncidents.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GestionIncidents.Controllers
{
    [Authorize(Roles = "Utilisateur")]
    public class UtilisateurController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<BaseUser> _userManager;
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;

        public UtilisateurController(
            ApplicationDbContext context,
            UserManager<BaseUser> userManager,
            IUserService userService,
            INotificationService notificationService)
        {
            _context = context;
            _userManager = userManager;
            _userService = userService;
            _notificationService = notificationService;
        }
//////////////////////////////////////////
public async Task<IActionResult> Index()
{
    // Récupérer l'ID de l'utilisateur connecté
    var userIdString = _userManager.GetUserId(User);
    if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
    var currentUserId = int.Parse(userIdString);

    // Récupérer uniquement les incidents de cet utilisateur
    var incidents = await _context.Incidents
        .Where(i => i.PourUtilisateurId == currentUserId)
        .Include(i => i.AffecteA) // si tu veux afficher le technicien affecté
        .OrderByDescending(i => i.DateCreation)
        .ToListAsync();

    // Construire le ViewModel pour le dashboard
    var viewModel = new DashboardViewModel
    {
        TotalIncidents = incidents.Count,
        IncidentsOuverts = incidents.Count(i => i.Statut == IncidentStatus.Ouvert 
                                              || i.Statut == IncidentStatus.EnCours 
                                              || i.Statut == IncidentStatus.Reouvert),
        IncidentsFermes = incidents.Count(i => i.Statut == IncidentStatus.Resolu 
                                             || i.Statut == IncidentStatus.Ferme),
        IncidentsRecents = incidents.Take(5).ToList() // 5 derniers incidents
    };

    return View(viewModel);
}

/// 
        public async Task<IActionResult> MesIncidents()
        {
            var userIdString = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
            var currentUserId = int.Parse(userIdString);

            var incidents = await _context.Incidents
                .Where(i => i.PourUtilisateurId == currentUserId)
                .Include(i => i.AffecteA)
                .OrderByDescending(i => i.DateCreation)
                .ToListAsync();

            return View(incidents);
        }

        [HttpGet]
        public async Task<IActionResult> CreerIncident()
        {
            var allUsers = await _userService.GetAllUsersAsync();
            var viewModel = new IncidentFormViewModel
            {
                // ▼▼▼ CORRECTION ICI ▼▼▼
                TechniciensList = allUsers
                    .Where(t => t.Role == UserRole.Technicien && t.Statut == StatutCompte.Actif)
                    .Select(t => new SelectListItem($"{t.Prenom} {t.Nom} ({t.Specialite})", t.Id.ToString()))
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreerIncident(
            [Bind("Titre,Description,Type,Priorite,AffecteAId")] IncidentFormViewModel viewModel)
        {
            var userIdString = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
            var currentUserId = int.Parse(userIdString);
            
            viewModel.PourUtilisateurId = currentUserId;
            ModelState.Remove(nameof(viewModel.PourUtilisateurId));
            
            if (!ModelState.IsValid)
            {
                var allUsers = await _userService.GetAllUsersAsync();
                // ▼▼▼ CORRECTION ICI ▼▼▼
                viewModel.TechniciensList = allUsers
                    .Where(t => t.Role == UserRole.Technicien && t.Statut == StatutCompte.Actif)
                    .Select(t => new SelectListItem($"{t.Prenom} {t.Nom} ({t.Specialite})", t.Id.ToString()));
                return View(viewModel);
            }

            var incident = new Incident
            {
                Titre = viewModel.Titre,
                Description = viewModel.Description,
                Type = viewModel.Type,
                Priorite = viewModel.Priorite,
                PourUtilisateurId = currentUserId,
                CreeParId = currentUserId,
                AffecteAId = viewModel.AffecteAId > 0 ? viewModel.AffecteAId : null,
                Statut = IncidentStatus.Ouvert,
                DateCreation = DateTime.UtcNow
            };

            _context.Incidents.Add(incident);
            await _context.SaveChangesAsync();

            // --- NOTIFICATION FOR MANAGER ---
            // ▼▼▼ CORRECTION ICI ▼▼▼
            var tousLesUtilisateurs = await _userService.GetAllUsersAsync();
            var responsable = tousLesUtilisateurs.FirstOrDefault(u => u.Role == UserRole.Responsable);

            if (responsable != null)
            {
                await _notificationService.CreateNotificationAsync(
                    responsable.Id,
                    $"Nouvel incident '{incident.Titre}' créé par {User.Identity?.Name}.",
                    $"/Responsable/ModifierIncident/{incident.Id}"
                );
            }

            TempData["SuccessMessage"] = $"Votre incident '{viewModel.Titre}' a été créé.";
            return RedirectToAction(nameof(Index));
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReouvrirIncident(int id)
        {
            var userIdString = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
            var currentUserId = int.Parse(userIdString);

            var incident = await _context.Incidents.FirstOrDefaultAsync(i => i.Id == id && i.PourUtilisateurId == currentUserId);

            if (incident == null) return NotFound();

            if (incident.Statut == IncidentStatus.Resolu)
            {
                incident.Statut = IncidentStatus.Reouvert;
                await _context.SaveChangesAsync();

                // --- NOTIFICATIONS FOR MANAGER AND TECHNICIAN ---
                // ▼▼▼ CORRECTION ICI ▼▼▼
                var tousLesUtilisateurs = await _userService.GetAllUsersAsync();
                var responsable = tousLesUtilisateurs.FirstOrDefault(u => u.Role == UserRole.Responsable);
                
                if (responsable != null)
                {
                    await _notificationService.CreateNotificationAsync(
                        responsable.Id,
                        $"L'incident #{incident.Id} a été réouvert par l'utilisateur.",
                        $"/Responsable/ModifierIncident/{incident.Id}"
                    );
                }
                if (incident.AffecteAId.HasValue)
                {
                    await _notificationService.CreateNotificationAsync(
                        incident.AffecteAId.Value,
                        $"L'incident #{incident.Id} que vous aviez résolu a été réouvert.",
                        $"/Technicien/GererIncident/{incident.Id}"
                    );
                }

                TempData["SuccessMessage"] = "L'incident a été réouvert et sera réexaminé.";
            }
            else
            {
                TempData["ErrorMessage"] = "Cet incident ne peut pas être réouvert.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> NoterSatisfaction(int id, int note)
        {
            var userIdString = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
            var currentUserId = int.Parse(userIdString);

            var incident = await _context.Incidents.FirstOrDefaultAsync(i => i.Id == id && i.PourUtilisateurId == currentUserId);

            if (incident != null && incident.Statut == IncidentStatus.Resolu && incident.Satisfaction == null)
            {
                incident.Satisfaction = note;
                incident.Statut = IncidentStatus.Ferme; 
                await _context.SaveChangesAsync();
                return Ok(new { message = "Merci pour votre retour !" });
            }
            
            return BadRequest(new { message = "Impossible de noter cet incident." });
        }
    }
}