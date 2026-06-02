using GestionIncidents.DTOs;
using GestionIncidents.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GestionIncidents.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<BaseUser> _userManager;
        private readonly SignInManager<BaseUser> _signInManager;

        public AccountController(UserManager<BaseUser> userManager, SignInManager<BaseUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken] // Enlever temporairement pour tests via Postman (voir notes)
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1) Trouver l'utilisateur par email
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Tentative de connexion invalide.");
                return View(model);
            }

            // 2) Vérifier le mot de passe (sans se baser sur UserName)
            var check = await _signInManager.CheckPasswordSignInAsync(user, model.MotDePasse, lockoutOnFailure: false);

            if (check.Succeeded)
            {
                // 3) Créer la session / cookie
                await _signInManager.SignInAsync(user, isPersistent: false);

                // 4) Redirection par rôle
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault();

                if (role == "Responsable")
                    return RedirectToAction("Index", "Responsable");
                if (role == "Technicien")
                    return RedirectToAction("Index", "Technicien");

                return RedirectToAction("Index", "Utilisateur");
            }

            if (check.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Compte verrouillé.");
                return View(model);
            }

            if (check.IsNotAllowed)
            {
                ModelState.AddModelError(string.Empty, "Connexion non autorisée.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Tentative de connexion invalide.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
    }
}
