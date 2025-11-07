using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.DTOs.Response;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces.Repositories;

namespace FinanceTracker.Application.Services.CategoryService;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var categories = await _repository.GetAllAsync(cancellationToken);
        if (categories == null)
            return null;

        var categoriesDtos = new List<CategoryDto>();
        foreach (var c in categories)
        {
            categoriesDtos.Add(new CategoryDto()
            {
                Id = c.Id,
                Name = c.Name,
                Type = c.Type.ToString()
            });
        }

        return categoriesDtos;
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdAsync(id, cancellationToken);
        return category == null
            ? null
            : new CategoryDto() { Id = category.Id, Name = category.Name, Type = category.Type.ToString() };
    }

    public async Task<Guid?> CreateAsync(CreateCategoryDto categoryDto, CancellationToken cancellationToken)
    {
        var existingCategory = await _repository.GetByNameAsync(categoryDto.Name, cancellationToken);
        if (existingCategory != null && existingCategory.Type == categoryDto.Type)
            return null;
        
        var category = new Category(
            Guid.NewGuid(),
            categoryDto.Name,
            (int)categoryDto.Type);
        
        var id = await _repository.AddAsync(category, cancellationToken);
        return id;
    }

    public async Task<bool> UpdateAsync(UpdateCategoryDto categoryDto, CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdAsync(categoryDto.Id, cancellationToken);
        if (category == null) return false;

        if(await _repository.RecordExistsByNameAsync(categoryDto.Name, cancellationToken))
            return false;
        
        if (!string.IsNullOrWhiteSpace(categoryDto.Name))
            category.UpdateName(categoryDto.Name);
        if (categoryDto.Type != null)
            category.UpdateType((int)categoryDto.Type);

        return await _repository.UpdateAsync(category, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken);
}