using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Abstraction.Api.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;

namespace FinanceTracker.Api.Controllers;

public class TelegramController : BaseApiController
{
    public TelegramController(ILogger<TelegramController> logger) : base(logger)
    {
    }

    // [HttpPost("update")]
    // public async Task<IActionResult> Update([FromBody] Update update, CancellationToken cancellationToken)
    // {
    //     Logger.LogInformation("Получен update из телеграмм");
    // }
}