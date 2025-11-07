using System;

namespace FinanceTracker.Application.DTOs.Response;

public class TransactionDto
{
    public Guid Id { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public CategoryDto Category { get; set; }
}