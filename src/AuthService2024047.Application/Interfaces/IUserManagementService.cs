using AuthService2024047.Application.DTOs;

namespace AuthService2024047.Application.Interfaces;

public interface IUserMangmentService
{
    Task<UserResponseDto> UpdateUserRolAsync(string userId, string roleName);
    Task<IReadOnlyList<string>> GetUserRoleAsync(string userId);
    Task<IReadOnlyList<UserResponseDto>> GetUserByRoleAsync(string roleName);
}