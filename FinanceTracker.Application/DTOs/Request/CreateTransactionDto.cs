using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Application.DTOs.Request;

public class CreateTransactionDto
{
    public string Description { get; set; }
    [Required]
    public decimal Amount { get; set; }
    [Required]
    public DateTime TransactionDate { get; set; }
    [Required]
    public Guid CategoryId { get; set; }
}