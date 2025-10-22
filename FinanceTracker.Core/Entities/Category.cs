using System;

namespace FinanceTracker.Core.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Enums.Type Type { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Category(Guid id, string name, int type)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));

        Id = id;
        Name = name;
        Type = (Enums.Type)type;
        CreatedAt = DateTime.UtcNow;
    }

    public Category(Guid id, string name, int type, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));

        Id = id;
        Name = name;
        Type = (Enums.Type)type;
        CreatedAt = createdAt;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
        Name = name;
    }

    public void UpdateType(int type) =>
        Type = (Enums.Type)type;
}