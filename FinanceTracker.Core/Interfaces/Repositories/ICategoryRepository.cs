using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.Interfaces.Repositories;

public interface ICategoryRepository
{
    public Task<Category> GetByIdAsync(Guid id);
    public Task<IEnumerable<Category>> GetAllAsync();
    public Task<Guid> AddAsync(Category category);
    public Task<bool> UpdateAsync(Category category);
    public Task<bool> DeleteAsync(Guid id);
}