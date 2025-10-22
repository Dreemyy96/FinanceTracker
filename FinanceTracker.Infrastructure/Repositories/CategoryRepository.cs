using System;
using System.Collections.Generic;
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

    public async Task<Category> GetByIdAsync(Guid id)
    {
        const string sqlCommand = "SELECT * FROM categoriy WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var localId = (Guid)reader["id"];
            var name = (string)reader["name"];
            var type = (int)reader["type"];
            var createdAt = (DateTime)reader["created_at"];

            return new Category(localId, name, type, createdAt);
        }

        return null;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        const string sqlCommand = "SELECT * FROM category";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var categories = new List<Category>();

        while (await reader.ReadAsync())
        {
            var localId = (Guid)reader["id"];
            var name = (string)reader["name"];
            var type = (int)reader["type"];
            var createdAt = (DateTime)reader["created_at"];

            categories.Add(new Category(localId, name, type));
        }

        return categories;
    }

    public async Task<Guid> AddAsync(Category category)
    {
        const string sqlCommand = "INSERT INTO category(id, name, type, created_at)" +
                                  "VALUES (@id, @name, @type, @created_at)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", category.Id);
        command.Parameters.AddWithValue("@name", category.Name);
        command.Parameters.AddWithValue("@type", category.Type);
        command.Parameters.AddWithValue("@created_at", category.CreatedAt);

        await command.ExecuteNonQueryAsync();
        return category.Id;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        const string sqlCommand = @"UPDATE category SET name = @name, type = @type WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", category.Id);
        command.Parameters.AddWithValue("@name", category.Name);
        command.Parameters.AddWithValue("@type", category.Type);

        var affectedRows = await command.ExecuteNonQueryAsync();
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        const string sqlCommand = "DELETE FROM category WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        var affectedRow = await command.ExecuteNonQueryAsync();
        return affectedRow > 0;
    }
}