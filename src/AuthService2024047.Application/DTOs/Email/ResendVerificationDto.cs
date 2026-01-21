using System.ComponentModel.DataAnnotations;

namespace AuthService2024047.Application.DTOs.Email;

public class ResendVetificationDto
{
    [Required]
    [EmailAddress]
    public string Email {get; set;} = string.Empty;
}