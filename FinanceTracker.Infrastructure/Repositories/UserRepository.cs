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

public class UserRepository : IUserRepository
{
    private readonly DbContext _context;

    public UserRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sqlCommand = @"SELECT * FROM users";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        var reader = await command.ExecuteReaderAsync(cancellationToken);

        var users = new List<ApplicationUser>();

        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(new ApplicationUser(reader.GetGuid(0), reader.GetString(1), (Roles)reader.GetInt32(4),
                reader.GetString(5), reader.GetString(2), lastName: reader.GetString(3)));
        }

        return users;
    }

    public async Task<ApplicationUser> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"SELECT * FROM users WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            var localId = reader.GetGuid(0);
            var firstName = reader.GetString(1);
            var middleName = reader.GetString(2);
            var lastName = reader.GetString(3);
            var role = (Roles)reader.GetInt32(4);
            var email = reader.GetString(5);
            var passwordHash = reader.GetString(7);

            return new ApplicationUser(
                localId,
                firstName,
                role,
                email,
                passwordHash: passwordHash,
                middleName: middleName,
                lastName: lastName);
        }

        return null;
    }

    public async Task<ApplicationUser> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"SELECT * FROM users WHERE email = @email";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@email", email);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            var localId = reader.GetGuid(0);
            var firstName = reader["first_name"] as string;
            var middleName = reader["middle_name"] as string;
            var lastName = reader["last_name"] as string;
            var role = (Roles)reader.GetInt32(4);
            var userEmail = reader["email"] as string;
            var passwordHash = reader["password_hash"] as string;

            return new ApplicationUser(
                localId,
                firstName,
                role,
                userEmail,
                passwordHash: passwordHash,
                middleName: middleName,
                lastName: lastName);
        }

        return null;
    }


    public async Task<Guid> AddAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"INSERT INTO users(id, first_name, middle_name, last_name, role, email, password_hash, created_at, is_deleted)
VALUES (@id, @first_name, @middle_name, @last_name, @role, @email, @password_hash, @created_at,  @is_deleted)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", user.Id);
        command.Parameters.AddWithValue("@first_name", user.FirstName);
        command.Parameters.AddWithValue("@middle_name", user.MiddleName);
        command.Parameters.AddWithValue("@last_name", user.LastName);
        command.Parameters.AddWithValue("@role", (int)user.Role);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@password_hash", user.PasswordHash);
        command.Parameters.AddWithValue("@is_deleted", user.IsDeleted);
        command.Parameters.AddWithValue("@created_at", user.CreatedAt);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return user.Id;
    }

    public async Task<Guid> AddUserWithGoogleAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"INSERT INTO users(id, first_name, role, email, google_id, created_at, is_deleted)
VALUES (@id, @first_name, @role, @email, @google_id, @created_at, @is_deleted)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", user.Id);
        command.Parameters.AddWithValue("@first_name", user.FirstName);
        command.Parameters.AddWithValue("@role", (int)user.Role);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@google_id", user.GoogleId);
        command.Parameters.AddWithValue("@created_at", user.CreatedAt);
        command.Parameters.AddWithValue("@is_deleted", user.IsDeleted);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return user.Id;
    }

    public async Task<Guid> AddUserWithYandexAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"INSERT INTO users(id, first_name, role, email, yandex_id, created_at, is_deleted)
VALUES (@id, @first_name, @role, @email, @yandex_id, @created_at, @is_deleted)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", user.Id);
        command.Parameters.AddWithValue("@first_name", user.FirstName);
        command.Parameters.AddWithValue("@role", (int)user.Role);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@yandex_id", user.YandexId);
        command.Parameters.AddWithValue("@created_at", user.CreatedAt);
        command.Parameters.AddWithValue("@is_deleted", user.IsDeleted);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return user.Id;
    }

    public async Task<bool> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"UPDATE users 
SET first_name = @first_name, middle_name = @middle_name, last_name = @last_name, email = @email, phone_number = @phone_number, telegram_username = @telegram_username
WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", user.Id);
        command.Parameters.AddWithValue("@first_name", user.FirstName);
        command.Parameters.AddWithValue("@middle_name", user.MiddleName);
        command.Parameters.AddWithValue("@last_name", user.LastName);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@phone_number", user.PhoneNumber);
        command.Parameters.AddWithValue("@telegram_username", user.TelegramUsername);

        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> UpdateLastLoginAtAsync(Guid id, DateTime lastLoginAt, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"UPDATE users SET last_login_at = @last_login_at
WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@last_login_at", lastLoginAt);

        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> UpdatePasswordHashAsync(Guid id, string passwordHash, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"UPDATE users SET password_hash = @password_hash where id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@password_hash", passwordHash);

        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> SetGoogleId(Guid id, string googleId, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"UPDATE users SET google_id = @google_id WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@google_id", googleId);
        command.Parameters.AddWithValue("@id", id);

        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> SetYandexId(Guid id, string yandexId, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"UPDATE users SET yandex_id = @yandex_id WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@yandex_id", yandexId);
        command.Parameters.AddWithValue("@id", id);

        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand = "UPDATE users SET is_deleted = true WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        var affectedRow = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRow > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand = "DELETE FROM users WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        var affectedRow = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRow > 0;
    }
}