using FinanceTracker.Core.ConfigModels;
using Npgsql;
using Microsoft.Extensions.Options;

namespace FinanceTracker.Infrastructure.Data;

public class DbContext
{
    private readonly string _connection;

    public DbContext(IOptions<NpgsqlConfigModel> connectionConfigModel)
    {
        _connection = connectionConfigModel.Value.ConnectionString;
    }

    public NpgsqlConnection CreateConnection() => new NpgsqlConnection(_connection);
}