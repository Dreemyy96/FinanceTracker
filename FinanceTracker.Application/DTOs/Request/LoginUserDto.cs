using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Application.DTOs.Request;

public class LoginUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}