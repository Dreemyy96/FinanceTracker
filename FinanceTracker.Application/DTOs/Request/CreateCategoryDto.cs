using FinanceTracker.Core.Enums;

namespace FinanceTracker.Application.DTOs.Request;

public class CreateCategoryDto
{
    public string Name { get; set; }
    public Type Type { get; set; }
}