using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.DTOs.Response;

namespace FinanceTracker.Application.Services.CategoryService;

public interface ICategoryService
{
    public Task<IEnumerable<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);
    public Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<Guid?> CreateAsync(CreateCategoryDto categoryDto, CancellationToken cancellationToken);
    public Task<bool> UpdateAsync(UpdateCategoryDto categoryDto, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}