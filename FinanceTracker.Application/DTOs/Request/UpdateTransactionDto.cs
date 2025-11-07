using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Application.DTOs.Request;

public class UpdateTransactionDto
{
    [Required]
    public Guid Id { get; set; }
    public string Description { get; set; }
    public decimal? Amount { get; set; }
    public Guid? CategoryId { get; set; }
}