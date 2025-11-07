using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.Interfaces.Repositories;

public interface IUserRepository
{
    public Task<IEnumerable<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken);
    public Task<ApplicationUser> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<ApplicationUser> GetByEmailAsync(string email, CancellationToken cancellationToken);
    public Task<Guid> AddAsync(ApplicationUser user, CancellationToken cancellationToken);
    public Task<Guid> AddUserWithGoogleAsync(ApplicationUser user, CancellationToken cancellationToken);
    public Task<Guid> AddUserWithYandexAsync(ApplicationUser user, CancellationToken cancellationToken);
    public Task<bool> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken);
    public Task<bool> UpdateLastLoginAtAsync(Guid id, DateTime lastLoginAt, CancellationToken cancellationToken);
    public Task<bool> UpdatePasswordHashAsync(Guid id, string passwordHash, CancellationToken cancellationToken);
    public Task<bool> SetGoogleId(Guid id, string googleId, CancellationToken cancellationToken);
    public Task<bool> SetYandexId(Guid id, string yandexId, CancellationToken cancellationToken);
    public Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}