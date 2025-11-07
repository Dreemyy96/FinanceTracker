using System;
using FinanceTracker.Core.Enums;

namespace FinanceTracker.Application.DTOs.Response;

public class ApplicationUserDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public Roles Role { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string TelegramUsername { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastLoginAt { get; set; }
}