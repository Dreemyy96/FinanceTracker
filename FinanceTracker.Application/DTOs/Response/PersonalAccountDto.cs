using System;

namespace FinanceTracker.Application.DTOs.Response;

public class PersonalAccountDto
{
    public Guid Id { get; set; }
    public decimal Balance { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
}