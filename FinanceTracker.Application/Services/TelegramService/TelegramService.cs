using Telegram.Bot;

namespace FinanceTracker.Application.Services.TelegramService;

public class TelegramService : ITelegramService
{
    private readonly ITelegramBotClient _botClient;
    
    public TelegramService(ITelegramBotClient botClient)
    {
        _botClient = botClient;
    }
    
}