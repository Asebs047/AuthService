using System.Collections.Specialized;

namespace AuthService2024047.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailVerificationAsync(string email, string username, string token);
    Task SendPasswordResetAsync(string email, string username, string token);
    Task SendWelcomeAsync(string email, string username);
}