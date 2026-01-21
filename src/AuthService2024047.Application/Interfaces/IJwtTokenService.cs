using AuthService2024047.Domain.Entities;

namespace AuthService2024047.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}