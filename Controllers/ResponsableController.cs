using GestionIncidents.Data;
using GestionIncidents.DTOs;
using GestionIncidents.Enums;
using GestionIncidents.interfaces;
using GestionIncidents.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace GestionIncidents.Controllers
{
    [Authorize(Roles = "Responsable")]
    public class ResponsableController : Controller
    {
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _context;
        private readonly ISuggestionService _suggestionService;

        public ResponsableController(
            IUserService userService,
            ApplicationDbContext context,
            ISuggestionService suggestionService)
        {
            _userService = userService;
            _context = context;
            _suggestionService = suggestionService;
        }

        public async Task<IActionResult> Index()
        {
            var allIncidents = await _context.Incidents
                .Include(i => i.PourUtilisateur)
                .OrderByDescending(i => i.DateCreation)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalIncidents = allIncidents.Count,
                IncidentsFermes = allIncidents.Count(i => i.Statut == IncidentStatus.Ferme),
                IncidentsOuverts = allIncidents.Count(i => i.Statut == IncidentStatus.Ouvert || i.Statut == IncidentStatus.EnCours || i.Statut == IncidentStatus.Reouvert),
                IncidentsRecents = allIncidents.Take(5).ToList()
            };

            return View(viewModel);
        }

        #region Technician Management
        //  Technician  
        #endregion

        #region User Management

        [HttpGet]
        public async Task<IActionResult> Utilisateurs(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var allAppUsers = await _userService.GetAllUsersAsync();
            var users = allAppUsers.Where(u => u.Role == UserRole.Utilisateur);

            if (!string.IsNullOrEmpty(searchString))
            {
                users = users.Where(u => 
                    (u.Nom?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (u.Prenom?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (u.Email?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false)
                );
            }

            var userDtos = users.Select(u => new UserDetailsDto
            {
                Id = u.Id, Prenom = u.Prenom, Nom = u.Nom, Email = u.Email,
                Service = u.Service, NumeroBureau = u.NumeroBureau, Statut = u.Statut
            }).ToList();

            return View(userDtos);
        }
        
        [HttpGet]
        public IActionResult AjouterUtilisateur()
        {
            var viewModel = new UtilisateurFormViewModel();
            return View("UpsertUtilisateur", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> ModifierUtilisateur(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null || user.Role != UserRole.Utilisateur) return NotFound();

            var viewModel = new UtilisateurFormViewModel
            {
                Id = user.Id, Nom = user.Nom ?? "", Prenom = user.Prenom ?? "", Email = user.Email ?? "",
                Service = user.Service, NumeroBureau = user.NumeroBureau
            };
            return View("UpsertUtilisateur", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpsertUtilisateur(UtilisateurFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("UpsertUtilisateur", viewModel);
            }

            if (viewModel.Id == 0) // Create
            {
                if (string.IsNullOrEmpty(viewModel.MotDePasse))
                {
                    ModelState.AddModelError("MotDePasse", "Le mot de passe est requis pour un nouvel utilisateur.");
                    return View("UpsertUtilisateur", viewModel);
                }
                var registerDto = new RegisterDto
                {
                    Nom = viewModel.Nom, Prenom = viewModel.Prenom, Email = viewModel.Email,
                    MotDePasse = viewModel.MotDePasse, Role = UserRole.Utilisateur,
                    Service = viewModel.Service, NumeroBureau = viewModel.NumeroBureau
                };
                var (result, _) = await _userService.CreateUserAsync(registerDto);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "L'utilisateur a été créé avec succès.";
                }
                else
                {
                    foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
                    return View("UpsertUtilisateur", viewModel);
                }
            }
            else 
            {
                var updateDto = new UpdateUserDto
                {
                    Nom = viewModel.Nom, Prenom = viewModel.Prenom, Email = viewModel.Email,
                    Service = viewModel.Service, NumeroBureau = viewModel.NumeroBureau
                };
                await _userService.UpdateUserAsync(viewModel.Id, updateDto);
              
                TempData["SuccessMessage"] = "L'utilisateur a été modifié avec succès.";
            }

            return RedirectToAction(nameof(Utilisateurs));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerStatutUtilisateur(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null || user.Role != UserRole.Utilisateur) return NotFound();

            var newStatus = user.Statut == StatutCompte.Actif ? StatutCompte.Suspendu : StatutCompte.Actif;
            await _userService.UpdateUserStatusAsync(id, newStatus);
            TempData["SuccessMessage"] = $"Le statut de l'utilisateur {user.Prenom} {user.Nom} a été mis à jour.";
            return RedirectToAction(nameof(Utilisateurs));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerUtilisateur(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null || user.Role != UserRole.Utilisateur) return NotFound();

            try
            {
                await _userService.DeleteUserAsync(id);
                TempData["SuccessMessage"] = $"L'utilisateur {user.Prenom} {user.Nom} a été supprimé.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = $"Impossible de supprimer {user.Prenom} {user.Nom} car il/elle est lié(e) à un ou plusieurs incidents.";
            }
            return RedirectToAction(nameof(Utilisateurs));
        }

        #endregion

        #region Incident Management

   
        [HttpGet]
public async Task<IActionResult> Incidents(string typeFiltre)
{
    var query = _context.Incidents.AsQueryable();

    if (!string.IsNullOrEmpty(typeFiltre))
    {
        query = query.Where(i => i.Type.ToUpper() == typeFiltre.ToUpper());
    }

    
    var availableTypes = await _context.Incidents
        .Select(i => i.Type)
        .Distinct()
        .OrderBy(t => t)
        .ToListAsync();

    var allIncidents = await query
        .Include(i => i.PourUtilisateur)
        .Include(i => i.AffecteA)
        .OrderByDescending(i => i.DateCreation)
        .ToListAsync();

    var settings = await _context.AppSettings.FirstOrDefaultAsync() ?? new AppSettings();

    var viewModel = new IncidentListViewModel 
    { 
        Settings = settings,
        TypeFiltre = typeFiltre,
        Incidents = new List<IncidentRowViewModel>(),
        AvailableTypes = availableTypes 
    };



    var activeTechnicians = (await _userService.GetAllUsersAsync())
        .Where(t => t.Role == UserRole.Technicien && t.Statut == StatutCompte.Actif);

    foreach (var incident in allIncidents)
    {
        UserDetailsDto? suggestion = null;
        if (incident.AffecteAId == null)
        {
            suggestion = await _suggestionService.GetSuggestedTechnicianAsync(incident);
        }
        viewModel.Incidents.Add(new IncidentRowViewModel
        {
            Incident = incident,
            TechnicienSuggere = suggestion
        });
    }

    var allTechniciensSimple = activeTechnicians.Select(t => new
    {
        Value = t.Id,
        Text = $"{t.Prenom} {t.Nom} ({t.Specialite ?? "N/A"})"
    }).ToList();

    ViewData["AllTechniciensJson"] = JsonSerializer.Serialize(allTechniciensSimple);
    return View(viewModel);
}
        [HttpGet]
        public async Task<IActionResult> IncidentsDuJour()
        {
            var today = DateTime.UtcNow.Date;
            var incidents = await _context.Incidents
                .Include(i => i.PourUtilisateur)
                .Include(i => i.AffecteA)
                .Where(i => i.DateCreation.ToUniversalTime().Date == today)
                .OrderByDescending(i => i.DateCreation)
                .ToListAsync();

            return View(incidents);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignerIncident(int incidentId, int technicienId)
        {
            var incident = await _context.Incidents.FindAsync(incidentId);
            if (incident == null) return NotFound();

            var technicien = await _userService.GetUserByIdAsync(technicienId);
            if (technicien == null || technicien.Role != UserRole.Technicien)
            {
                TempData["ErrorMessage"] = "Le technicien sélectionné n'est pas valide.";
                return RedirectToAction(nameof(Incidents));
            }

            incident.AffecteAId = technicienId;
            incident.Statut = IncidentStatus.EnCours;
            _context.Incidents.Update(incident);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"L'incident a été assigné avec succès à {technicien.Prenom} {technicien.Nom}.";
            return RedirectToAction(nameof(Incidents));
        }

        [HttpGet]

        /////////////////////////////////
        #region Technician Management

        public async Task<IActionResult> Techniciens(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var users = await _userService.GetAllUsersAsync();
            var techniciens = users.Where(u => u.Role == UserRole.Technicien);

            if (!String.IsNullOrEmpty(searchString))
            {
                string lowerSearchString = searchString.ToLower();
                techniciens = techniciens.Where(t =>
                    (t.Nom?.ToLower().Contains(lowerSearchString) ?? false) ||
                    (t.Prenom?.ToLower().Contains(lowerSearchString) ?? false) ||
                    (t.Email?.ToLower().Contains(lowerSearchString) ?? false) ||
                    (t.Specialite?.ToLower().Contains(lowerSearchString) ?? false)
                );
            }
            return View(techniciens.ToList());
        }

        [HttpGet]
        public IActionResult AjouterTechnicien()
        {
            // Correction for 'required' properties: Initialize them
            var model = new RegisterDto
            {
                Nom = "",
                Prenom = "",
                Email = "",
                MotDePasse = "",
                Role = UserRole.Technicien
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterTechnicien([Bind("Nom,Prenom,Email,MotDePasse,Specialite")] RegisterDto dto)
        {
            dto.Role = UserRole.Technicien;
            ModelState.Remove("Service");
            ModelState.Remove("NumeroBureau");

            if (!ModelState.IsValid) return View(dto);

            var (result, _) = await _userService.CreateUserAsync(dto);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Le technicien {dto.Prenom} {dto.Nom} a été créé avec succès.";
                return RedirectToAction(nameof(Techniciens));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> ModifierTechnicien(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null || user.Role != UserRole.Technicien) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModifierTechnicien(int id, [Bind("Id,Nom,Prenom,Email,Statut,Specialite")] UserDetailsDto dto)
        {
            if (id != dto.Id) return BadRequest();
            if (!ModelState.IsValid) return View(dto);

            var updateDto = new UpdateUserDto
            {
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                Email = dto.Email,
                Statut = dto.Statut,
                Specialite = dto.Specialite
            };
            await _userService.UpdateUserAsync(id, updateDto);
            TempData["SuccessMessage"] = $"Le technicien {dto.Prenom} {dto.Nom} a été modifié avec succès.";
            return RedirectToAction(nameof(Techniciens));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerStatutTechnicien(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var newStatus = user.Statut == StatutCompte.Actif ? StatutCompte.Suspendu : StatutCompte.Actif;
            await _userService.UpdateUserStatusAsync(id, newStatus);
            TempData["SuccessMessage"] = $"Le statut du technicien {user.Prenom} {user.Nom} a été mis à jour.";
            return RedirectToAction(nameof(Techniciens));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerTechnicien(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            try
            {
                await _userService.DeleteUserAsync(id);
                TempData["SuccessMessage"] = $"Le technicien {user.Prenom} {user.Nom} a été supprimé.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = $"Impossible de supprimer {user.Prenom} {user.Nom} car il/elle est assigné(e) à un ou plusieurs incidents.";
            }
            return RedirectToAction(nameof(Techniciens));
        }

        #endregion

       


        [HttpGet]
        public async Task<IActionResult> CreerIncident()
        {
            var viewModel = new IncidentFormViewModel();
            await PopulateViewModelLists(viewModel);
            return View("UpsertIncident", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> ModifierIncident(int id)
        {
            var incident = await _context.Incidents.Include(i => i.PourUtilisateur).FirstOrDefaultAsync(i => i.Id == id);
            if (incident == null) return NotFound();
            
            var suggestedTechnician = await _suggestionService.GetSuggestedTechnicianAsync(incident);

            var viewModel = new IncidentFormViewModel
            {
                Id = incident.Id, Titre = incident.Titre, Description = incident.Description,
                Type = incident.Type, PourUtilisateurId = incident.PourUtilisateurId,
                AffecteAId = incident.AffecteAId ?? 0, Priorite = incident.Priorite, Statut = incident.Statut,
                TechnicienSuggere = suggestedTechnician, UtilisateurConcerne = incident.PourUtilisateur
            };

            await PopulateViewModelLists(viewModel);
            return View("UpsertIncident", viewModel);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpsertIncident(IncidentFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateViewModelLists(viewModel);
                return View("UpsertIncident", viewModel);
            }

            if (viewModel.Id == 0) // Create
            {
                var currentUserEmail = User.FindFirstValue(ClaimTypes.Email);
                var responsable = await _context.Users.OfType<Responsable>().FirstOrDefaultAsync(r => r.Email == currentUserEmail);
                if (responsable == null)
                {
                    ModelState.AddModelError("", "Compte responsable non trouvé pour la création.");
                    await PopulateViewModelLists(viewModel);
                    return View("UpsertIncident", viewModel);
                }
                
                var incident = new Incident
                {
                    Titre = viewModel.Titre,
                    Description = viewModel.Description,
                    Type = viewModel.Type,
                    DateCreation = DateTime.UtcNow,
                    PourUtilisateurId = viewModel.PourUtilisateurId,
                    CreeParId = responsable.Id,
                    Priorite = viewModel.Priorite,
                    Statut = IncidentStatus.Ouvert,
                    AffecteAId = viewModel.AffecteAId == 0 ? null : viewModel.AffecteAId
                };

                if (incident.AffecteAId.HasValue)
                {
                    incident.Statut = IncidentStatus.EnCours;
                }

                _context.Incidents.Add(incident);
                TempData["SuccessMessage"] = "L'incident a été créé avec succès.";
            }
            else // Update
            {
                var incidentFromDb = await _context.Incidents.FindAsync(viewModel.Id);
                if (incidentFromDb == null) return NotFound();

                incidentFromDb.Titre = viewModel.Titre;
                incidentFromDb.Description = viewModel.Description;
                incidentFromDb.Type = viewModel.Type;
                incidentFromDb.PourUtilisateurId = viewModel.PourUtilisateurId;
                incidentFromDb.Priorite = viewModel.Priorite;
                incidentFromDb.Statut = viewModel.Statut;

                if (incidentFromDb.AffecteAId == null && viewModel.AffecteAId > 0)
                {
                    incidentFromDb.AffecteAId = viewModel.AffecteAId;
                    if (incidentFromDb.Statut == IncidentStatus.Ouvert)
                    {
                        incidentFromDb.Statut = IncidentStatus.EnCours;
                    }
                }
                else if (viewModel.AffecteAId == 0)
                {
                    incidentFromDb.AffecteAId = null;
                }
                
                _context.Incidents.Update(incidentFromDb);
                TempData["SuccessMessage"] = "L'incident a été modifié avec succès.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Incidents));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerIncident(int id)
        {
            var incident = await _context.Incidents.FindAsync(id);
            if (incident == null)
            {
                TempData["ErrorMessage"] = "Incident non trouvé.";
                return RedirectToAction(nameof(Incidents));
            }

            try
            {
                _context.Incidents.Remove(incident);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"L'incident '{incident.Titre}' a été supprimé avec succès.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "Impossible de supprimer cet incident car il est peut-être lié à d'autres données.";
            }

            return RedirectToAction(nameof(Incidents));
        }
        
        [HttpGet]
        public async Task<JsonResult> GetSuggestionForType(string incidentType)
        {
            if (string.IsNullOrEmpty(incidentType)) return Json(null);

            var tempIncident = new Incident { Type = incidentType, Titre = "", Description = "" };
            var suggestion = await _suggestionService.GetSuggestedTechnicianAsync(tempIncident);
            return Json(suggestion);
        }
        #endregion

        #region Parametres
        [HttpGet]
        public async Task<IActionResult> Parametres()
        {
            var settings = await _context.AppSettings.FirstOrDefaultAsync();
            if (settings == null)
            {
                settings = new AppSettings();
                _context.AppSettings.Add(settings);
                await _context.SaveChangesAsync();
            }
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Parametres(
            [Bind("Id,AutoAssignEnabled,AutoAssignTimeoutMinutes,DefaultPriority,DefaultPriorityForMateriel,DefaultPriorityForLogiciel")] AppSettings settings)
        {
            if (ModelState.IsValid)
            {
                _context.AppSettings.Update(settings);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Les paramètres ont été enregistrés avec succès.";
                return RedirectToAction(nameof(Parametres));
            }
            return View(settings);
        }
        #endregion

        #region Statistics & Settings
        
        
        [HttpGet]
        public IActionResult Statistiques()
        {
            var ratedIncidents = _context.Incidents
                .Where(i => i.Satisfaction.HasValue && i.AffecteAId.HasValue)
                .Include(i => i.AffecteA)
                .ToList();

            var viewModel = new SatisfactionStatsViewModel
            {
                TotalRatedIncidents = ratedIncidents.Count,
                AverageSatisfaction = ratedIncidents.Any() ? ratedIncidents.Average(i => i.Satisfaction!.Value) : 0,
                TechniciansStats = ratedIncidents
                    .Where(i => i.AffecteA != null)
                    .GroupBy(i => i.AffecteA!) 
                    .Select(g => new TechnicianSatisfactionDto
                    {
                        TechnicianName = (g.Key != null && g.Key.Prenom != null && g.Key.Nom != null) ? $"{g.Key.Prenom} {g.Key.Nom}" : "Unknown",
                        RatedIncidentsCount = g.Count(),
                        AverageScore = g.Average(i => i.Satisfaction!.Value)
                    })
                    .OrderByDescending(t => t.AverageScore)
                    .ToList()
            };

            return View(viewModel);
        }


        #endregion

        #region Private Methods
        private async Task PopulateViewModelLists(IncidentFormViewModel viewModel)
        {
            var allUsers = await _userService.GetAllUsersAsync();
            viewModel.UtilisateursList = allUsers.Where(u => u.Role == UserRole.Utilisateur)
                .Select(u => new SelectListItem($"{u.Prenom} {u.Nom}", u.Id.ToString()));
            viewModel.TechniciensList = allUsers
                .Where(t => t.Role == UserRole.Technicien && t.Statut == StatutCompte.Actif)
                .Select(t => new SelectListItem($"{t.Prenom} {t.Nom} ({t.Specialite ?? "N/A"})", t.Id.ToString()));
        }
        #endregion
    }
}