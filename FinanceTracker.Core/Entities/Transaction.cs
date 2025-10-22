using System;

namespace FinanceTracker.Core.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public string Description { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; }

    public Transaction(Guid id, string description, decimal amount, DateTime transactionDate, Guid categoryId, Category category)
    {
        if(string.IsNullOrWhiteSpace(description)) throw new ArgumentNullException(nameof(description));
        if(amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));

        Id = id;
        Description = description;
        Amount = amount;
        TransactionDate = transactionDate;
        CategoryId = categoryId;
        Category = category;
    }
}