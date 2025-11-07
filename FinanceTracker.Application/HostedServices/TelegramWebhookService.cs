using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Core.ConfigModels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace FinanceTracker.Application.HostedServices;

public class TelegramWebhookService : IHostedService
{
    private readonly ITelegramBotClient _botClient;
    private readonly ILogger<TelegramWebhookService> _logger;
    private readonly TelegramConfigModel _telegramConfig;

    public TelegramWebhookService(ITelegramBotClient botClient, ILogger<TelegramWebhookService> logger,
        IOptions<TelegramConfigModel> telegramConfig)
    {
        _botClient = botClient;
        _logger = logger;
        _telegramConfig = telegramConfig.Value;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _botClient.SetWebhook(_telegramConfig.WebhookAddress, cancellationToken: cancellationToken);
        _logger.LogInformation("Webhook for telegram successfully installed");
        
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _botClient.DeleteWebhook(cancellationToken: cancellationToken);
        _logger.LogInformation("Webhook for telegram dropped");
        
        return Task.CompletedTask;
    }
}