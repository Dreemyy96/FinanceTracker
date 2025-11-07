using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.DTOs.Response;
using FinanceTracker.Core.ConfigModels;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Enums;
using FinanceTracker.Core.Exceptions;
using FinanceTracker.Core.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FinanceTracker.Application.Services.IdentityService;

public class IdentityService : IIdentityService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtConfigModel _jwtConfig;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

    public IdentityService(IUserRepository userRepository, IOptions<JwtConfigModel> jwtConfig,
        IPasswordHasher<ApplicationUser> passwordHasher)
    {
        _userRepository = userRepository;
        _jwtConfig = jwtConfig.Value;
        _passwordHasher = passwordHasher;
    }

    public async Task<IEnumerable<ApplicationUserDto>> GetAllUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        if (users == null)
            return null;

        var usersDtos = new List<ApplicationUserDto>();
        foreach (var u in users)
        {
            usersDtos.Add(new ApplicationUserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                MiddleName = u.MiddleName,
                LastName = u.LastName,
                Role = u.Role,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                TelegramUsername = u.TelegramUsername,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            });
        }

        return usersDtos;
    }

    public async Task<ApplicationUserDto> GetUserByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null) return null;
        return new ApplicationUserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            MiddleName = user.MiddleName,
            LastName = user.LastName,
            Role = user.Role,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            TelegramUsername = user.TelegramUsername,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }

    public async Task<Guid> RegisterUserAsync(CreateUserDto userDto, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(userDto.Email, cancellationToken);
        if (user != null) throw new EmailAlreadyUsedException("Пользователь с таким Email уже существует");

        var names = userDto.FullName.Split(' ');
        var newUser = new ApplicationUser(Guid.NewGuid(), names[1],
            Roles.User, userDto.Email, names[2], names[0]);
        newUser.SetPasswordHash(_passwordHasher.HashPassword(newUser, userDto.Password));

        var id = await _userRepository.AddAsync(newUser, cancellationToken);
        return id;
    }

    public async Task<Guid> RegisterWithGoogleAsync(GoogleUserDto googleUserDto,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(googleUserDto.Email, cancellationToken);
        if (user == null)
        {
            var appUser = new ApplicationUser(
                Guid.NewGuid(),
                googleUserDto.Name,
                Roles.User,
                googleUserDto.Email,
                googleId: googleUserDto.GoogleId);

            await _userRepository.AddUserWithGoogleAsync(appUser, cancellationToken);

            return appUser.Id;
        }
        else if (user.GoogleId == null)
        {
            await _userRepository.SetGoogleId(user.Id, googleUserDto.GoogleId, cancellationToken);
        }

        return user.Id;
    }

    public async Task<Guid> RegisterWithYandexAsync(YandexUserDto yandexUserDto,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(yandexUserDto.Email, cancellationToken);
        if (user == null)
        {
            var appUser = new ApplicationUser(Guid.NewGuid(), yandexUserDto.FirstName,
                Roles.User, yandexUserDto.Email, yandexId: yandexUserDto.YandexId, lastName: yandexUserDto.LastName);

            await _userRepository.AddUserWithYandexAsync(appUser, cancellationToken);

            return appUser.Id;
        }
        else if (user.YandexId == null)
        {
            await _userRepository.SetYandexId(user.Id, yandexUserDto.YandexId, cancellationToken);
        }

        return user.Id;
    }

    public async Task<bool> ValidateCreditialsAsync(LoginUserDto userDto, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(userDto.Email, cancellationToken);
        if (user == null) throw new UserNotFoundException("Пользователь с таким email не найден");
        return _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, userDto.Password) ==
               PasswordVerificationResult.Success;
    }

    public async Task<string> GenerateJwtTokenAsync(string email, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken) ??
                   throw new UserNotFoundException("Пользователь не найден");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        SymmetricSecurityKey signingKey = new(Encoding.UTF8.GetBytes(_jwtConfig.SecretKey));

        var jwtToken = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_jwtConfig.ExpiredTimeAtMinutes),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        await _userRepository.UpdateLastLoginAtAsync(user.Id, DateTime.UtcNow, cancellationToken);

        return new JwtSecurityTokenHandler().WriteToken(jwtToken);
    }

    public async Task<bool> UpdateUserInfoAsync(UpdateUserDto userDto, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(userDto.Id, cancellationToken);
        if (user == null) throw new UserNotFoundException("Пользователь не найден!");

        if (!string.IsNullOrWhiteSpace(userDto.FirstName))
            user.UpdateFirstName(userDto.FirstName);
        if (!string.IsNullOrWhiteSpace(userDto.MiddleName))
            user.UpdateMiddleName(userDto.MiddleName);
        if (!string.IsNullOrWhiteSpace(userDto.LastName))
            user.UpdateLastName(userDto.LastName);
        if (!string.IsNullOrWhiteSpace(userDto.Email))
            user.UpdateEmail(userDto.Email);
        if (!string.IsNullOrWhiteSpace(userDto.PhoneNumber))
            user.UpdatePhone(userDto.PhoneNumber);
        if (!string.IsNullOrWhiteSpace(userDto.TelegramUsername))
            user.UpdateTelegramUsername(userDto.TelegramUsername);

        return await _userRepository.UpdateAsync(user, cancellationToken);
    }

    public async Task<bool> UpdatePasswordAsync(ChangePasswordDto changePasswordDto,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(changePasswordDto.Id, cancellationToken);
        if (user == null) throw new UserNotFoundException("Пользователь не найден");

        if (_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, changePasswordDto.OldPassword) ==
            PasswordVerificationResult.Success)
        {
            var newPasswordHash = _passwordHasher.HashPassword(user, changePasswordDto.NewPassword);
            return await _userRepository.UpdatePasswordHashAsync(user.Id, newPasswordHash, cancellationToken);
        }

        return false;
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken) =>
        await _userRepository.SoftDeleteAsync(id, cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        await _userRepository.DeleteAsync(id, cancellationToken);
}