using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FinanceTracker.Abstraction.Api.Base;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class BaseApiController : ControllerBase
{
    protected ILogger Logger { get; }

    protected BaseApiController()
    {
    }

    protected BaseApiController(ILogger logger)
    {
        Logger = logger;
    }
}