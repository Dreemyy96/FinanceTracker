using System;
using FinanceTracker.Core.Enums;

namespace FinanceTracker.Core.Entities;

public class ApplicationUser
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string MiddleName { get; private set; }
    public string LastName { get; private set; }
    public Roles Role { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string PasswordHash { get; private set; }
    public string TelegramUsername { get; private set; }
    public bool IsDeleted { get; private set; } = false;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime LastLoginAt { get; private set; }
    public string GoogleId { get; private set; }
    public string YandexId { get; private set; }

    public ApplicationUser(Guid id, string firstName, Roles role, string email, string middleName = null,
        string lastName = null, string phoneNumber = null, string passwordHash = null, string telegramUsername = null,
        string googleId = null, string yandexId = null)
    {
        Id = id;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Role = role;
        Email = email;
        PhoneNumber = phoneNumber;
        PasswordHash = passwordHash;
        TelegramUsername = telegramUsername;
        GoogleId = googleId;
        YandexId = yandexId;
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentNullException(nameof(passwordHash));
        PasswordHash = passwordHash;
    }

    public void UpdateFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentNullException(nameof(firstName));
        FirstName = firstName;
    }

    public void UpdateLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentNullException(nameof(lastName));
        LastName = lastName;
    }

    public void UpdateMiddleName(string middleName) => MiddleName = middleName;

    public void UpdateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentNullException(nameof(email));
        Email = email;
    }

    public void UpdatePhone(string phoneNumber) => PhoneNumber = phoneNumber;
    public void UpdateTelegramUsername(string telegramUsername) => TelegramUsername = telegramUsername;
}