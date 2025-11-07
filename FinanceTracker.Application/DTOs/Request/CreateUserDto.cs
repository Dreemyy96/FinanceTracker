using System.ComponentModel.DataAnnotations;
using FinanceTracker.Core.Enums;

namespace FinanceTracker.Application.DTOs.Request;

public class CreateUserDto
{
    [Required]
    public string FullName { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [MinLength(6)]
    public string Password { get; set; }
    [Required]
    [Compare("Password",  ErrorMessage = "The passwords do not match.")]
    public string RepeatPassword { get; set; }
}