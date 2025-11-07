using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Abstraction.Api.Base;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.Services.IdentityService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FinanceTracker.Api.Controllers;

[AllowAnonymous]
public class AuthController : BaseApiController
{
    private readonly IIdentityService _identityService;

    public AuthController(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    [SwaggerIgnore]
    [HttpGet("google-login")]
    public IActionResult GoogleLogin()
    {
        var redirectUrl = Url.Action("GoogleCallback", "Auth", null, Request.Scheme);
        var properties = new AuthenticationProperties
        {
            RedirectUri = redirectUrl,
            AllowRefresh = true
        };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [SwaggerIgnore]
    [HttpGet("yandex-login")]
    public IActionResult YandexLogin()
    {
        var redirectUrl = Url.Action("YandexCallback", "Auth", null, Request.Scheme);
        var properties = new AuthenticationProperties
        {
            RedirectUri = redirectUrl,
            AllowRefresh = true
        };
        return Challenge(properties, "Yandex");
    }

    [SwaggerIgnore]
    [HttpGet("google-callback")]
    public async Task<IActionResult> GoogleCallback(CancellationToken cancellationToken)
    {
        var result = await HttpContext.AuthenticateAsync("TempCookie");
        if (!result.Succeeded)
            return BadRequest("Не удалость аутентифицироваться через Google!");

        var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;
        var name = result.Principal.FindFirst(ClaimTypes.Name)?.Value;
        var googleId = result.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(email))
            return BadRequest("Не удалось получить email");

        var googleUser = new GoogleUserDto
        {
            Email = email,
            Name = name,
            GoogleId = googleId
        };
        await _identityService.RegisterWithGoogleAsync(googleUser, cancellationToken);

        var token = await _identityService.GenerateJwtTokenAsync(googleUser.Email, cancellationToken);

        await HttpContext.SignOutAsync("TempCookie");

        return Ok(token);
    }

    [SwaggerIgnore]
    [HttpGet("yandex-callback")]
    public async Task<IActionResult> YandexCallback(CancellationToken cancellationToken)
    {
        var result = await HttpContext.AuthenticateAsync("TempCookie");
        if (!result.Succeeded)
            return BadRequest("Не удалость аутентифицироваться через Yandex!");

        var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;
        var yandexId = result.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var firstName = result.Principal.FindFirst("urn:yandex:first_name")?.Value;
        var lastName = result.Principal.FindFirst("urn:yandex:last_name")?.Value;

        if (string.IsNullOrWhiteSpace(email))
            return BadRequest("Не удалось получить email");

        var yandexUser = new YandexUserDto
        {
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            YandexId = yandexId
        };
        await _identityService.RegisterWithYandexAsync(yandexUser, cancellationToken);

        var token = await _identityService.GenerateJwtTokenAsync(yandexUser.Email, cancellationToken);

        await HttpContext.SignOutAsync("TempCookie");

        return Ok(token);
    }

    [SwaggerIgnore]
    [HttpGet("test-auth-service")]
    public IActionResult TestGoogleAuth()
    {
        // Простая HTML страница для тестирования
        var html = @"
        <!DOCTYPE html>
        <html>
        <head>
            <title>Test Auth</title>
        </head>
        <body>
            <h1>Test Google Authentication</h1>
            <a href=""/api/auth/google-login"" target=""_blank"">
                Click here to test Google Login
            </a>
            <h1>Test Yandex Authentication</h1>
            <a href=""/api/auth/yandex-login"" target=""_blank"">
                Click here to test Yandex Login
            </a>
            <p>After authorization, check the URL for the callback response.</p>
        </body>
        </html>";

        return Content(html, "text/html");
    }
}