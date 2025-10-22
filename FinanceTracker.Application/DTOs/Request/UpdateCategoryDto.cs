using System;
using Type = FinanceTracker.Core.Enums.Type;

namespace FinanceTracker.Application.DTOs.Request;

public class UpdateCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Type? Type { get; set; }
}