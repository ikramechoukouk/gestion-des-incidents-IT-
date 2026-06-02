using Microsoft.AspNetCore.Identity;
using GestionIncidents.Models;
using GestionIncidents.Enums;
namespace GestionIncidents.Data
{
    public static class ContextSeed
    {
    
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleManager)
        {
            string[] roles = { "Responsable", "Technicien", "Utilisateur" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
                }
            }
        }

      
        //  SEED UTILISATEURS (3 comptes par défaut)
        
        public static async Task SeedUsersAsync(UserManager<BaseUser> userManager)
        {
            // ── 1. RESPONSABLE 
            await CreateIfNotExists(
                userManager,
                user: new Responsable
                {
                    Nom          = "Alaoui",
                    Prenom       = "Karim",
                    Email        = "karim.alaoui@ministere.ma",
                    UserName     = "KarimAlaoui",
                   Statut       = StatutCompte.Actif,
                    DateCreation = DateTime.UtcNow,
                   Role = UserRole.Responsable
                },
                password: "Responsable@2025!",
                role: "Responsable"
            );

            // ── 2. TECHNICIEN 
            await CreateIfNotExists(
                userManager,
                user: new Technicien
                {
                    Nom             = "benali",
                    Prenom          = "ahmed",
                    Email           = " ahmed.benali@ministere.ma",
                    UserName        = "ahmedbenali",
                   Statut       = StatutCompte.Actif,
                    DateCreation    = DateTime.UtcNow,
                    Role            = UserRole.Technicien,
                    Specialite      = "Réseau & Infrastructure",
                    DateIntegration = DateTime.UtcNow
                },
                password: "Technicien@2025!",
                role: "Technicien"
            );

            // ── 3. UTILISATEUR ──────────────────────────────────────
            await CreateIfNotExists(
                userManager,
                user: new Utilisateur
                {
                    Nom           = "Cherkaoui",
                    Prenom        = "Ines",
                    Email         = "ines.cherkaoui@ministere.ma",
                    UserName      = "InesCherkaoui",
                    Statut       = StatutCompte.Actif,
                    DateCreation  = DateTime.UtcNow,
                    Role          = UserRole.Utilisateur,
                    Service       = "Direction des Systèmes d'Information",
                    NumeroBureau  = "B-204"
                },
                password: "Utilisateur@2025!",
                role: "Utilisateur"
            );
        }


        //  HELPER PRIVÉ : créer seulement si absent
        
        private static async Task CreateIfNotExists(
            UserManager<BaseUser> userManager,
            BaseUser user,
            string password,
            string role)
        {
            // Vérifie si l'email existe déjà 
            var existing = await userManager.FindByEmailAsync(user.Email!);
            if (existing != null) return;

            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
            else
            {
                // Log les erreurs sans crasher l'app au démarrage
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                Console.WriteLine($"[ContextSeed] Échec création {user.Email}: {errors}");
            }
        }
    }
}