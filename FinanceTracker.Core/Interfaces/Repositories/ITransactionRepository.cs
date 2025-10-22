using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.Interfaces.Repositories;

public interface ITransactionRepository
{
    public Task<IEnumerable<Transaction>> GetAllWithoutCategoryAsync();
    public Task<IEnumerable<Transaction>> GetAllAsync();
    public Task<Transaction> GetByIdAsync(Guid id);
    public Task<Transaction> GetByIdWithoutCategoryAsync(Guid id);
    public Task<Guid> AddAsync(Transaction transaction);
    public Task<bool> UpdateAsync(Transaction transaction);
    public Task<bool> DeleteAsync(Guid id);
}