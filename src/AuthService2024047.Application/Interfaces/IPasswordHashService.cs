namespace AuthService2024047.Application.Interfaces;

public interface IPasswordHashService
{
    string hashPassword(string password);
    bool verifyPassword(string password, string hashPassword);
}