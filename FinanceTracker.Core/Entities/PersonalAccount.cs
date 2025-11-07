using System;

namespace FinanceTracker.Core.Entities;

public class PersonalAccount
{
    public Guid Id { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid UserId { get; private set; }
    public ApplicationUser User { get; private set; }

    public PersonalAccount(Guid id, decimal balance, DateTime? updatedAt, Guid userId, ApplicationUser user = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(balance);

        Id = id;
        Balance = balance;
        UpdatedAt = updatedAt;
        UserId = userId;
        User = user;
    }
}