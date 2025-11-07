using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Infrastructure.Data;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces.Repositories;
using Npgsql;

namespace FinanceTracker.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly DbContext _context;

    public CategoryRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<Category> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand = "SELECT * FROM category WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            var localId = (Guid)reader["id"];
            var name = (string)reader["name"];
            var type = (int)reader["type"];
            var createdAt = (DateTime)reader["created_at"];

            return new Category(localId, name, type, createdAt);
        }

        return null;
    }

    public async Task<Category> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        const string sqlCommand = "SELECT * FROM category WHERE name = @name";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@name", name);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            var localId = (Guid)reader["id"];
            var catName = (string)reader["name"];
            var type = (int)reader["type"];
            var createdAt = (DateTime)reader["created_at"];

            return new Category(localId, catName, type, createdAt);
        }

        return null;
    }

    public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sqlCommand = "SELECT * FROM category";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var categories = new List<Category>();

        while (await reader.ReadAsync(cancellationToken))
        {
            var localId = (Guid)reader["id"];
            var name = (string)reader["name"];
            var type = (int)reader["type"];
            var createdAt = (DateTime)reader["created_at"];

            categories.Add(new Category(localId, name, type));
        }

        return categories;
    }

    public async Task<bool> RecordExistsByNameAsync(string name, CancellationToken cancellationToken)
    {
        const string sqlCommand = "SELECT EXISTS(SELECT 1 FROM category WHERE name = @name)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@name", name);

        var res = (bool)(await command.ExecuteScalarAsync(cancellationToken) ?? false);
        return res;
    }

    public async Task<Guid> AddAsync(Category category, CancellationToken cancellationToken)
    {
        const string sqlCommand = "INSERT INTO category(id, name, type, created_at)" +
                                  "VALUES (@id, @name, @type, @created_at)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", category.Id);
        command.Parameters.AddWithValue("@name", category.Name);
        command.Parameters.AddWithValue("@type", (int)category.Type);
        command.Parameters.AddWithValue("@created_at", category.CreatedAt);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return category.Id;
    }

    public async Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"UPDATE category SET name = @name, type = @type WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", category.Id);
        command.Parameters.AddWithValue("@name", category.Name);
        command.Parameters.AddWithValue("@type", (int)category.Type);

        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand = "DELETE FROM category WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        var affectedRow = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRow > 0;
    }
}