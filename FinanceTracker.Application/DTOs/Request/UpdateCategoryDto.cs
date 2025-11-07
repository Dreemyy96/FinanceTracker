using System;
using System.ComponentModel.DataAnnotations;
using Type = FinanceTracker.Core.Enums.Type;

namespace FinanceTracker.Application.DTOs.Request;

public class UpdateCategoryDto
{
    [Required]
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Type? Type { get; set; }
}