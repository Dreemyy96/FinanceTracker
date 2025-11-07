
namespace FinanceTracker.Core.ConfigModels;

public class NpgsqlConfigModel
{
    public string Host { get; init; }
    public int Port { get; init; }
    public string Database { get; init; }
    public string Username { get; init; }
    public string Password { get; init; }
    
    public string ConnectionString => $"host={Host};port={Port};database={Database};username={Username};password={Password}";
}