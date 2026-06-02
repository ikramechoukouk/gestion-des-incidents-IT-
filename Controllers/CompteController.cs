using GestionIncidents.DTOs;
using GestionIncidents.interfaces;
using GestionIncidents.Models;
using GestionIncidents.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GestionIncidents.Controllers
{
    [Authorize] 
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;
        private readonly UserManager<BaseUser> _userManager;

        public ProfileController(IUserService userService, UserManager<BaseUser> userManager)
        {
            _userService = userService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> MonProfil()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var userId))
            {
                return Unauthorized("User ID is missing or invalid.");
            }

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var viewModel = new ProfileViewModel
            {
                Nom = user.Nom,
                Prenom = user.Prenom,
                Email = user.Email,
                Service = user.Service,
                NumeroBureau = user.NumeroBureau,
                Specialite = user.Specialite,
                Role = user.Role
            };

            ViewData["ChangePasswordModel"] = new ChangePasswordViewModel();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonProfil(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ChangePasswordModel"] = new ChangePasswordViewModel();
                return View(model);
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var userId))
            {
                return Unauthorized("User ID is missing or invalid.");
            }
            
            var updateDto = new UpdateUserDto
            {
                Nom = model.Nom,
                Prenom = model.Prenom,
                Email = model.Email,
                Service = model.Service,
                NumeroBureau = model.NumeroBureau,
                Specialite = model.Specialite
            };

            await _userService.UpdateUserAsync(userId, updateDto);
            TempData["SuccessMessage"] = "Votre profil a été mis à jour avec succès.";
            return RedirectToAction(nameof(MonProfil));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerMotDePasse(ChangePasswordViewModel model)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var userId))
            {
                return Unauthorized("User ID is missing or invalid.");
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return NotFound("Utilisateur introuvable.");
            }

            // Always reload profile data to display in case of any error
            var userDetails = await _userService.GetUserByIdAsync(userId);
            if (userDetails == null)
            {
                ModelState.AddModelError("", "Impossible de charger les détails du profil.");
                return View("MonProfil"); 
            }

            var mainViewModel = new ProfileViewModel
            {
                Nom = userDetails.Nom,
                Prenom = userDetails.Prenom,
                Email = userDetails.Email,
                Service = userDetails.Service,
                NumeroBureau = userDetails.NumeroBureau,
                Specialite = userDetails.Specialite,
                Role = userDetails.Role
            };

            // Set the active tab to 'password' for the view to re-render correctly
            ViewData["ActiveTab"] = "password";
            ViewData["ChangePasswordModel"] = model;

            if (!ModelState.IsValid)
            {
                return View("MonProfil", mainViewModel);
            }

            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Votre mot de passe a été changé avec succès.";
                return RedirectToAction(nameof(MonProfil));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            
            return View("MonProfil", mainViewModel);
        }
    }
}