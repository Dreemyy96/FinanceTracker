using System;

namespace FinanceTracker.Application.DTOs.Response;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
}