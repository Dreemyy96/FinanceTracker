namespace FinanceTracker.Core.ConfigModels;

public class JwtConfigModel
{
    public int ExpiredTimeAtMinutes { get; init; }
    public string SecretKey { get; init; }
    public string Issuer { get; init; }
    public string Audience { get; init; }
}