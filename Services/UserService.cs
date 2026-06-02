using GestionIncidents.DTOs;
using GestionIncidents.Enums;
using GestionIncidents.interfaces;
using GestionIncidents.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace GestionIncidents.Services

{

    public class UserService : IUserService

    {

        private readonly UserManager<BaseUser> _userManager;

        private readonly RoleManager<IdentityRole<int>> _roleManager;



        public UserService(UserManager<BaseUser> userManager, RoleManager<IdentityRole<int>> roleManager)

        {

            _userManager = userManager;

            _roleManager = roleManager;

        }
        private static string RoleNameFromEnum(UserRole role)

        {

            return role switch

            {

                UserRole.Technicien => "Technicien",

                UserRole.Utilisateur => "Utilisateur",

                UserRole.Responsable => "Responsable",

                _ => "Utilisateur"

            };

        }

        private static UserRole RoleEnumFromName(string roleName)

        {

            return roleName?.ToLowerInvariant() switch

            {

                "technicien" => UserRole.Technicien,

                "responsable" => UserRole.Responsable,

                "utilisateur" or "user" => UserRole.Utilisateur,

                _ => UserRole.Utilisateur

            };

        }



        public async Task<(IdentityResult, UserDetailsDto?)> CreateUserAsync(RegisterDto dto)

        {

            // Vérif email unique

            var existingUserByEmail = await _userManager.FindByEmailAsync(dto.Email);

            if (existingUserByEmail != null)

            {

                var result = IdentityResult.Failed(new IdentityError

                {

                    Code = "DuplicateEmail",

                    Description = $"L'email '{dto.Email}' est déjà utilisé par un autre compte."

                });

                return (result, null);

            }

            UserRole requestedRole = dto.Role;

            string roleName = RoleNameFromEnum(requestedRole);



            BaseUser userToCreate;

            if (requestedRole == UserRole.Technicien)

            {

                userToCreate = new Technicien

                {

                    Nom = dto.Nom,

                    Prenom = dto.Prenom,

                    Email = dto.Email,

                    UserName = $"{dto.Nom}{dto.Prenom}",

                    Statut = StatutCompte.Actif,

                    DateCreation = DateTime.UtcNow,

                    Specialite = dto.Specialite

                };

            }

            else if (requestedRole == UserRole.Responsable)

            {

                userToCreate = new Responsable

                {

                    Nom = dto.Nom,

                    Prenom = dto.Prenom,

                    Email = dto.Email,

                    UserName = $"{dto.Nom}{dto.Prenom}",

                    Statut = StatutCompte.Actif,

                    DateCreation = DateTime.UtcNow

                };

            }

            else 

            {

                userToCreate = new Utilisateur

                {

                    Nom = dto.Nom,

                    Prenom = dto.Prenom,

                    Email = dto.Email,

                    UserName = $"{dto.Nom}{dto.Prenom}",

                    Statut = StatutCompte.Actif,

                    DateCreation = DateTime.UtcNow,

                    Service = dto.Service,

                    NumeroBureau = dto.NumeroBureau

                };

            }



            var creationResult = await _userManager.CreateAsync(userToCreate, dto.MotDePasse);

            if (!creationResult.Succeeded) return (creationResult, null);

            if (!await _roleManager.RoleExistsAsync(roleName))

            {

                var createRoleResult = await _roleManager.CreateAsync(new IdentityRole<int>

                {

                    Name = roleName,

                    NormalizedName = roleName.ToUpperInvariant()

                });
            }

            await _userManager.AddToRoleAsync(userToCreate, roleName);



            var userDetails = await MapUserToDetailsDto(userToCreate);

            return (IdentityResult.Success, userDetails);

        }



        public async Task<UserDetailsDto?> GetUserByIdAsync(int id)

        {

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return null;

            return await MapUserToDetailsDto(user);

        }



        public async Task<List<UserDetailsDto>> GetAllUsersAsync()

        {

            var users = await _userManager.Users.ToListAsync();

            var userDtos = new List<UserDetailsDto>();

            foreach (var user in users)

            {

                userDtos.Add(await MapUserToDetailsDto(user));

            }

            return userDtos;

        }



        public async Task<UserDetailsDto?> UpdateUserAsync(int id, UpdateUserDto dto)

        {

            var userToUpdate = await _userManager.FindByIdAsync(id.ToString());

            if (userToUpdate == null) return null;



            userToUpdate.Nom = dto.Nom;

            userToUpdate.Prenom = dto.Prenom;

            userToUpdate.Email = dto.Email;



            if (userToUpdate is Technicien)

            {

                userToUpdate.UserName = dto.Email;

            }

            else if (userToUpdate is Utilisateur)

            {

                userToUpdate.UserName = $"{dto.Nom}{dto.Prenom}";

            }



            userToUpdate.Statut = dto.Statut;



            if (userToUpdate is Technicien technicien && dto.Specialite != null)

            {

                technicien.Specialite = dto.Specialite;

            }

            else if (userToUpdate is Utilisateur utilisateur)

            {

                if (dto.Service != null) utilisateur.Service = dto.Service;

                if (dto.NumeroBureau != null) utilisateur.NumeroBureau = dto.NumeroBureau;

            }



            var result = await _userManager.UpdateAsync(userToUpdate);

            if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));



            return await MapUserToDetailsDto(userToUpdate);

        }



        public async Task<bool> DeleteUserAsync(int id)

        {

            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);

            return result.Succeeded;

        }



        public async Task<bool> UpdateUserStatusAsync(int id, StatutCompte newStatus)

        {

            var userToUpdate = await _userManager.FindByIdAsync(id.ToString());

            if (userToUpdate == null) return false;

            userToUpdate.Statut = newStatus;

            var result = await _userManager.UpdateAsync(userToUpdate);

            return result.Succeeded;

        }



        private async Task<UserDetailsDto> MapUserToDetailsDto(BaseUser user)

        {

            var roles = await _userManager.GetRolesAsync(user);

            var roleName = roles.FirstOrDefault() ?? "Utilisateur";

            var userRole = RoleEnumFromName(roleName);



            var dto = new UserDetailsDto

            {

                Id = user.Id,

                Nom = user.Nom ?? string.Empty,

                Prenom = user.Prenom ?? string.Empty,

                Email = user.Email ?? string.Empty,

                Role = userRole,

                Statut = user.Statut,

                DateCreation = user.DateCreation

            };



            if (user is Technicien technicien)

            {

                dto.Specialite = technicien.Specialite;

            }

            else if (user is Utilisateur utilisateur)

            {

                dto.Service = utilisateur.Service;

                dto.NumeroBureau = utilisateur.NumeroBureau;

            }



            return dto;

        }

    }

}