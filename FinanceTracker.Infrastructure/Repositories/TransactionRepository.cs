using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces.Repositories;
using FinanceTracker.Infrastructure.Data;
using Npgsql;

namespace FinanceTracker.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly DbContext _context;

    public TransactionRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Transaction>> GetAllWithoutCategoryAsync(CancellationToken cancellationToken)
    {
        const string sqlCommand = @"SELECT * FROM transaction";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        var reader = await command.ExecuteReaderAsync(cancellationToken);

        var transactions = new List<Transaction>();

        while (await reader.ReadAsync(cancellationToken))
        {
            transactions.Add(new Transaction(reader.GetGuid(0), reader.GetString(1), reader.GetDecimal(2),
                reader.GetDateTime(3), reader.GetGuid(4), null));
        }

        return transactions;
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"SELECT t.id, t.description, t.amount, t.transaction_date, c.id, c.name, c.type, c.created_at 
FROM transaction AS t 
    JOIN category AS c ON t.category_id = c.id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        var reader = await command.ExecuteReaderAsync(cancellationToken);

        var transactions = new List<Transaction>();

        while (await reader.ReadAsync(cancellationToken))
        {
            transactions.Add(new Transaction(reader.GetGuid(0), reader.GetString(1), reader.GetDecimal(2),
                reader.GetDateTime(3), reader.GetGuid(4),
                new Category(reader.GetGuid(4), reader.GetString(5), reader.GetInt32(6), reader.GetDateTime(7))));
        }

        return transactions;
    }

    public async Task<Transaction> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"SELECT t.id, t.description, t.amount, t.transaction_date, c.id, c.name, c.type, c.created_at 
FROM transaction AS t 
    JOIN category AS c ON t.category_id = c.id 
WHERE t.id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            var localId = reader.GetGuid(0);
            var description = reader.GetString(1);
            var amount = reader.GetDecimal(2);
            var createdAt = reader.GetDateTime(3);

            var categoryId = reader.GetGuid(4);
            var categoryName = reader.GetString(5);
            var categoryType = reader.GetInt32(6);
            var categoryCreatedAt = reader.GetDateTime(7);

            var category = new Category(categoryId, categoryName, categoryType, categoryCreatedAt);

            return new Transaction(localId, description, amount, createdAt, category.Id, category);
        }

        return null;
    }

    public async Task<Transaction> GetByIdWithoutCategoryAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"SELECT t.id, t.description, t.amount, t.transaction_date, t.category_id
FROM transaction AS t 
WHERE t.id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            var localId = reader.GetGuid(0);
            var description = reader.GetString(1);
            var amount = reader.GetDecimal(2);
            var createdAt = reader.GetDateTime(3);
            var categoryId = reader.GetGuid(4);

            return new Transaction(localId, description, amount, createdAt, categoryId, null);
        }

        return null;
    }

    public async Task<Guid> AddAsync(Transaction transaction, CancellationToken cancellationToken)
    {
        const string sqlCommand = @"INSERT INTO transaction(id, description, amount, transaction_date, category_id)
VALUES (@id, @description, @amount, @transaction_date, @category_id)";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", transaction.Id);
        command.Parameters.AddWithValue("@description", transaction.Description);
        command.Parameters.AddWithValue("@amount", transaction.Amount);
        command.Parameters.AddWithValue("@transaction_date", transaction.TransactionDate);
        command.Parameters.AddWithValue("@category_id", transaction.CategoryId);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return transaction.Id;
    }

    public async Task<bool> UpdateAsync(Transaction transaction, CancellationToken cancellationToken)
    {
        const string sqlCommand =
            @"UPDATE transaction 
SET description = @description, amount = @amount, transaction_date = @transaction_date, category_id = @category_id 
WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", transaction.Id);
        command.Parameters.AddWithValue("@description", transaction.Description);
        command.Parameters.AddWithValue("@amount", transaction.Amount);
        command.Parameters.AddWithValue("@transaction_date", transaction.TransactionDate);
        command.Parameters.AddWithValue("@category_id", transaction.CategoryId);

        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sqlCommand = "DELETE FROM transaction WHERE id = @id";

        await using var connection = _context.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sqlCommand, connection);
        command.Parameters.AddWithValue("@id", id);

        var affectedRow = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRow > 0;
    }
}