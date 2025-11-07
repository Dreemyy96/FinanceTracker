using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.Interfaces.Repositories;

public interface ITransactionRepository
{
    public Task<IEnumerable<Transaction>> GetAllWithoutCategoryAsync(CancellationToken cancellationToken);
    public Task<IEnumerable<Transaction>> GetAllAsync(CancellationToken cancellationToken);
    public Task<Transaction> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<Transaction> GetByIdWithoutCategoryAsync(Guid id, CancellationToken cancellationToken);
    public Task<Guid> AddAsync(Transaction transaction, CancellationToken cancellationToken);
    public Task<bool> UpdateAsync(Transaction transaction, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}