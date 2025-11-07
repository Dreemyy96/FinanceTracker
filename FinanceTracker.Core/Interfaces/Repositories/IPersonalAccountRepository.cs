using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.Interfaces.Repositories;

public interface IPersonalAccountRepository
{
    public Task<PersonalAccount> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<IEnumerable<PersonalAccount>> GetAllAsync(CancellationToken cancellationToken);
    public Task<Guid> AddAsync(PersonalAccount account, CancellationToken cancellationToken);
    public Task<bool> UpdateAsync(PersonalAccount account, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}