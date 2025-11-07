using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities;

namespace FinanceTracker.Core.Interfaces.Repositories;

public interface ICategoryRepository
{
    public Task<Category> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<Category> GetByNameAsync(string name, CancellationToken cancellationToken);
    public Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken);
    public Task<bool> RecordExistsByNameAsync(string name, CancellationToken cancellationToken);
    public Task<Guid> AddAsync(Category category, CancellationToken cancellationToken);
    public Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}