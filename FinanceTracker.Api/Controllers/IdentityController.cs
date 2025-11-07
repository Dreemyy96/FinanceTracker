using System;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Abstraction.Api.Base;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.Services.IdentityService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FinanceTracker.Api.Controllers;

public class IdentityController : BaseApiController
{
    private readonly IIdentityService _identityService;

    public IdentityController(IIdentityService identityService, ILogger<IIdentityService> logger) : base(logger)
    {
        _identityService = identityService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _identityService.GetAllUsersAsync(cancellationToken);
        if (users != null)
            return Ok(users);
        Logger.LogWarning("Ни один пользователь не найден в системе!");
        return NotFound("Пользователи не найдены!");
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _identityService.GetUserByIdAsync(id, cancellationToken);
        if (user != null)
            return Ok(user);
        Logger.LogWarning("Не удалось найти пользователя с id: {0}", id);
        return NotFound("Пользователь не найден");
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUserAsync(CreateUserDto userDto, CancellationToken cancellationToken) =>
        Ok(await _identityService.RegisterUserAsync(userDto, cancellationToken));

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(LoginUserDto userDto, CancellationToken cancellationToken)
    {
        Logger.LogInformation($"Пользователь {userDto.Email} пытается авторизироваться в системе");
        if (await _identityService.ValidateCreditialsAsync(userDto, cancellationToken))
        {
            var token = await _identityService.GenerateJwtTokenAsync(userDto.Email, cancellationToken);
            Logger.LogInformation($"Пользователь {userDto.Email} авторизировался в системе");
            return Ok(token);
        }

        return BadRequest("Указаны неверные данные!");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateUserInfoAsync(UpdateUserDto userDto, CancellationToken cancellationToken) =>
        await _identityService.UpdateUserInfoAsync(userDto, cancellationToken)
            ? Ok("Информация о пользователе обновлена")
            : BadRequest("Не удалось обновить информацию о пользователе");

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePasswordAsync(ChangePasswordDto changePasswordDto,
        CancellationToken cancellationToken) =>
        await _identityService.UpdatePasswordAsync(changePasswordDto, cancellationToken)
            ? Ok("Пароль успешно изменен!")
            : BadRequest("Не удалось сменить пароль!");

    [HttpPut("deactivate/{id:guid}")]
    public async Task<IActionResult> SoftDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        if (await _identityService.SoftDeleteAsync(id, cancellationToken))
        {
            Logger.LogError("Пользователь с id {0} деактивирован", id);
            return Ok("Пользователь деактивирован");
        }

        return BadRequest("Не удалось деактивировать пользователя");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        if (await _identityService.DeleteAsync(id, cancellationToken))
        {
            Logger.LogError("Пользователь с id {0} удален", id);
            return Ok("Пользователь удален");
        }

        return BadRequest("Не удалось удалить пользователя");
    }
}