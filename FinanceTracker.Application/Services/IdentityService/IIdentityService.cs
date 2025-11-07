using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.DTOs.Response;

namespace FinanceTracker.Application.Services.IdentityService;

public interface IIdentityService
{
    public Task<IEnumerable<ApplicationUserDto>> GetAllUsersAsync(CancellationToken cancellationToken);
    public Task<ApplicationUserDto> GetUserByIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<Guid> RegisterUserAsync(CreateUserDto userDto, CancellationToken cancellationToken);
    public Task<Guid> RegisterWithGoogleAsync(GoogleUserDto googleUserDto, CancellationToken cancellationToken);
    public Task<Guid> RegisterWithYandexAsync(YandexUserDto yandexUserDto, CancellationToken cancellationToken);
    public Task<bool> ValidateCreditialsAsync(LoginUserDto userDto, CancellationToken cancellationToken);
    public Task<string> GenerateJwtTokenAsync(string email, CancellationToken cancellationToken);
    public Task<bool> UpdateUserInfoAsync(UpdateUserDto userDto, CancellationToken cancellationToken);
    public Task<bool> UpdatePasswordAsync(ChangePasswordDto changePasswordDto, CancellationToken cancellationToken);
    public Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}