namespace AuthService2024047.Application.DTOs;

public class AuthResponseDto
{
    public bool Succes {get; set;} = true;
    public string Message {get; set;} = string.Empty;
    public string Token {get; set;} = string.Empty;
    public UserDetailsDto UserDetails {get; set;} = new();
    public DateTime ExpireAt {get; set;}
}