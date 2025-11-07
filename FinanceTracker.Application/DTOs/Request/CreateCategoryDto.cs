using System.ComponentModel.DataAnnotations;
using FinanceTracker.Core.Enums;

namespace FinanceTracker.Application.DTOs.Request;

public class CreateCategoryDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    [Required]
    public Type Type { get; set; }
}