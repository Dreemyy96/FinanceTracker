using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Enums;
using FinanceTracker.Core.Interfaces.Repositories;
using FinanceTracker.Infrastructure.Data;
using Npgsql;

namespace FinanceTracker.Infrastructure.Repositories;

public class PersonalAccountRepository : IPersonalAccountRepository
{
    private readonly DbContext _context;

    public PersonalAccountRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<PersonalAccount> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"SELECT * FROM personal_accounts AS p 
    JOIN users AS u ON p.user_id = u.id 
         WHERE p.id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            var paId = reader.GetGuid(0);
            var paBalance = reader.GetDecimal(1);
            var paUpdatedAt = reader["updated_at"] as DateTime?;
            var paUserId = reader.GetGuid(3);

            var userFirstName = reader.GetString(5);
            var userMiddleName = reader["middle_name"] as string;
            var userLastName = reader["last_name"] as string;
            var userRole = (Roles)reader.GetInt32(8);
            var userEmail = reader.GetString(9);
            var userPhoneNumber = reader["phone_number"] as string;
            var userPasswordHash = reader["password_hash"] as string;
            var userTelegramUsername = reader["telegram_username"] as string;
            var userCreatedAt = reader.GetDateTime(14);
            var userLastLoginAt = reader["last_login_at"] as DateTime?;
            var userGoogleId = reader["google_id"] as string;
            var userYandexId = reader["yandex_id"] as string;

            var applicationUser = new ApplicationUser(paUserId, userFirstName, userRole, userEmail, userMiddleName,
                userLastName, userPhoneNumber, userPasswordHash, userTelegramUsername, userGoogleId, userYandexId);

            return new PersonalAccount(paId, paBalance, paUpdatedAt, paUserId, applicationUser);
        }

        return null;
    }

    public async Task<IEnumerable<PersonalAccount>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"SELECT * FROM personal_accounts AS p 
    JOIN users AS u ON p.user_id = u.id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var accounts = new List<PersonalAccount>();

        while (await reader.ReadAsync(cancellationToken))
        {
            var paId = reader.GetGuid(0);
            var paBalance = reader.GetDecimal(1);
            var paUpdatedAt = reader["updated_at"] as DateTime?;
            var paUserId = reader.GetGuid(3);

            var userFirstName = reader.GetString(5);
            var userMiddleName = reader["middle_name"] as string;
            var userLastName = reader["last_name"] as string;
            var userRole = (Roles)reader.GetInt32(8);
            var userEmail = reader.GetString(9);
            var userPhoneNumber = reader["phone_number"] as string;
            var userPasswordHash = reader["password_hash"] as string;
            var userTelegramUsername = reader["telegram_username"] as string;
            var userCreatedAt = reader.GetDateTime(14);
            var userLastLoginAt = reader["last_login_at"] as DateTime?;
            var userGoogleId = reader["google_id"] as string;
            var userYandexId = reader["yandex_id"] as string;

            var applicationUser = new ApplicationUser(paUserId, userFirstName, userRole, userEmail, userMiddleName,
                userLastName, userPhoneNumber, userPasswordHash, userTelegramUsername, userGoogleId, userYandexId);

            var account = new PersonalAccount(paId, paBalance, paUpdatedAt, paUserId, applicationUser);
            accounts.Add(account);
        }

        return accounts;
    }
    
    public async Task<Guid> AddAsync(PersonalAccount account, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"INSERT INTO personal_accounts(id, balance, updated_at, user_id)
VALUES (@id, @balance, @updated_at, @user_id)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", account.Id);
        command.Parameters.AddWithValue("@balance", account.Balance);
        command.Parameters.AddWithValue("@updated_at", account.UpdatedAt);
        command.Parameters.AddWithValue("@user_id", account.UserId);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return account.Id;
    }

    public async Task<bool> UpdateAsync(PersonalAccount account, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            "UPDATE personal_accounts SET balance = @balance, updated_at = @updated_at, user_id = @user_id WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", account.Id);
        command.Parameters.AddWithValue("@balance", account.Balance);
        command.Parameters.AddWithValue("@updated_at", account.UpdatedAt);
        command.Parameters.AddWithValue("@user_id", account.UserId);
        
        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            "DELETE FROM personal_accounts WHERE id = @id";
        
        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);
        
        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }
}