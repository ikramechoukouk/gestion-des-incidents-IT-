using GestionIncidents.DTOs;

using System.Collections.Generic;

using System.Threading.Tasks;

using GestionIncidents.Enums;

using Microsoft.AspNetCore.Identity; 



namespace GestionIncidents.interfaces

{

public interface IUserService

{

 Task<(IdentityResult, UserDetailsDto?)> CreateUserAsync(RegisterDto dto);



 Task<UserDetailsDto?> GetUserByIdAsync(int id);

 Task<List<UserDetailsDto>> GetAllUsersAsync();

 Task<UserDetailsDto?> UpdateUserAsync(int id, UpdateUserDto dto);

 Task<bool> DeleteUserAsync(int id);

 Task<bool> UpdateUserStatusAsync(int id, StatutCompte newStatus);

 }

}
