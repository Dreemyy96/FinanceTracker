using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Application.DTOs.Request;

public class ChangePasswordDto
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public string OldPassword { get; set; }
    [Required]
    [MinLength(6)]
    public string NewPassword { get; set; }
    [Required]
    [Compare("NewPassword", ErrorMessage = "The new passwords do not match.")]
    public string NewPasswordConfirmation { get; set; }
}