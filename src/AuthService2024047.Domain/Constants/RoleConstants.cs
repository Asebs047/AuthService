using AuthService2024047.Domain.Entities;

namespace AuthService2024047.Domain.Constatns;

public static class RoleConstants
{
    public const string ADMIN_ROLE = "ADMIN_ROLE";
    public const string USER_ROLE = "USER_ROLE";

    public static readonly string[] AllowedRoles = [ADMIN_ROLE, USER_ROLE];
}