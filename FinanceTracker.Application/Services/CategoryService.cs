using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.DTOs.Response;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces.Repositories;
using FinanceTracker.Core.Interfaces.Services;

namespace FinanceTracker.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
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

    public async Task<CategoryDto> GetByIdAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);
        return category == null
            ? null
            : new CategoryDto() { Id = category.Id, Name = category.Name, Type = category.Type.ToString() };
    }

    public async Task<Guid> CreateAsync(CreateCategoryDto categoryDto)
    {
        var category = new Category(
            Guid.NewGuid(),
            categoryDto.Name,
            (int)categoryDto.Type);

        var id = await _repository.AddAsync(category);
        return id;
    }

    public async Task<bool> UpdateAsync(UpdateCategoryDto categoryDto)
    {
        var category = await _repository.GetByIdAsync(categoryDto.Id);
        if (category == null) return false;

        if (!string.IsNullOrWhiteSpace(categoryDto.Name))
            category.UpdateName(categoryDto.Name);
        if (categoryDto.Type != null)
            category.UpdateType((int)categoryDto.Type);

        return await _repository.UpdateAsync(category);
    }

    public async Task<bool> DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
}