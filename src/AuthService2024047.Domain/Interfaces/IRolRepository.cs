
using AuthService2024047.Domain.Entities;

namespace AuthService2024047.Domain.interfaces;
public interface IRolRepository
{
    Task<Role?> GetByNameAsync(string name);
    Task<int> CountUsersInRoleAsync(string roleName);
    Task<IReadOnlyList<User>> GetUserByRoleAsync(string roleName);
    Task<IReadOnlyList<string>> GetUserRoleNamesAsync(string UserId);
}