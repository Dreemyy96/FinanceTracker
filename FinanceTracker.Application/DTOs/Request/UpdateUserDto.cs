using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Application.DTOs.Request;

public class UpdateUserDto
{
    [Required]
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [Phone]
    public string PhoneNumber { get; set; }
    public string TelegramUsername { get; set; }
}