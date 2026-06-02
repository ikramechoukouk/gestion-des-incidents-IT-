using GestionIncidents.Data;
using GestionIncidents.DTOs;
using GestionIncidents.Enums;
using GestionIncidents.interfaces; 
using GestionIncidents.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GestionIncidents.Controllers
{
    [Authorize(Roles = "Technicien")]
    public class TechnicienController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<BaseUser> _userManager;
        private readonly INotificationService _notificationService;

   
        public TechnicienController(
            ApplicationDbContext context, 
            UserManager<BaseUser> userManager, 
            INotificationService notificationService) 
        {
            _context = context;
            _userManager = userManager;
            _notificationService = notificationService; 
        }


public async Task<IActionResult> Index()
{
  
    var userIdString = _userManager.GetUserId(User);
    if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
    var currentUserId = int.Parse(userIdString);

    var incidents = await _context.Incidents
        .Where(i => i.AffecteAId == currentUserId)
        .Include(i => i.PourUtilisateur) 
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
        IncidentsRecents = incidents.Take(5).ToList() 
    };

    return View(viewModel);
}

                public async Task<IActionResult> MesIncidentsActifs()
        {
            var technicienId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var incidentsAssignes = await _context.Incidents
                .Where(i => i.AffecteAId == technicienId &&
                            (i.Statut == IncidentStatus.Ouvert ||
                             i.Statut == IncidentStatus.EnCours ||
                             i.Statut == IncidentStatus.Reouvert))
                .Include(i => i.PourUtilisateur)
                .OrderByDescending(i => i.Priorite)
                .ThenBy(i => i.DateCreation)
                .ToListAsync();

            return View(incidentsAssignes);
        }

        [HttpGet]
        public async Task<IActionResult> IncidentsDuJour()
        {
            var technicienId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var today = DateTime.UtcNow.Date;

            var incidents = await _context.Incidents
                .Where(i => i.AffecteAId == technicienId && i.DateCreation.ToUniversalTime().Date == today)
                .Include(i => i.PourUtilisateur)
                .OrderByDescending(i => i.DateCreation)
                .ToListAsync();
                
            return View(incidents);
        }

       
        [HttpGet]
        public async Task<IActionResult> TousMesIncidents()
        {
            var technicienId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var incidents = await _context.Incidents
                .Where(i => i.AffecteAId == technicienId)
                .Include(i => i.PourUtilisateur)
                .OrderByDescending(i => i.DateCreation)
                .ToListAsync();
                
            return View(incidents);
        }

       
        [HttpGet]
        public async Task<IActionResult> GererIncident(int id)
        {
            var technicienId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var incident = await _context.Incidents
                .Include(i => i.PourUtilisateur)
                .FirstOrDefaultAsync(i => i.Id == id && i.AffecteAId == technicienId);

            if (incident == null)
            {
                return NotFound();
            }

            var viewModel = new GererIncidentViewModel
            {
                IncidentId = incident.Id,
                IncidentDetails = incident,
                Rapport = incident.Rapport ?? ""
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GererIncident(GererIncidentViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                var incidentDetails = await _context.Incidents
                    .Include(i => i.PourUtilisateur)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.Id == viewModel.IncidentId);
                
                if (incidentDetails == null) return NotFound();
                
                viewModel.IncidentDetails = incidentDetails;
                return View(viewModel);
            }

            var technicienId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var incidentFromDb = await _context.Incidents
                .FirstOrDefaultAsync(i => i.Id == viewModel.IncidentId && i.AffecteAId == technicienId);

            if (incidentFromDb == null)
            {
                return NotFound();
            }

            incidentFromDb.Statut = IncidentStatus.Resolu;
            incidentFromDb.Rapport = viewModel.Rapport;

            _context.Incidents.Update(incidentFromDb);
            await _context.SaveChangesAsync();

          
            await _notificationService.CreateNotificationAsync(
                incidentFromDb.PourUtilisateurId,
                $"Votre incident '{incidentFromDb.Titre}' a été résolu.",
                $"/Utilisateur/Index"
            );

           var responsable = await _context.Responsables.FirstOrDefaultAsync();
            if (responsable != null)
            {
                var technicien = await _userManager.FindByIdAsync(technicienId.ToString());
                await _notificationService.CreateNotificationAsync(
                    responsable.Id,
                    $"L'incident #{incidentFromDb.Id} a été résolu par {technicien?.Prenom}.",
                    $"/Responsable/ModifierIncident/{incidentFromDb.Id}"
                );
            }
            
            TempData["SuccessMessage"] = "L'incident a été marqué comme résolu avec succès.";
            return RedirectToAction(nameof(Index));
        }
    }
}