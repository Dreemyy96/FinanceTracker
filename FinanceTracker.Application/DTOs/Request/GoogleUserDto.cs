using System;

namespace FinanceTracker.Application.DTOs.Request;

public class GoogleUserDto
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string GoogleId { get; set; }
}