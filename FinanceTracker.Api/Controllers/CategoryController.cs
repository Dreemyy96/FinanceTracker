using System;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Abstraction.Api.Base;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.Services.CategoryService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FinanceTracker.Api.Controllers;

public class CategoryController : BaseApiController
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger) : base(logger)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    [Route("{id:guid}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        if (category == null)
        {
            Logger.LogWarning("Категория не найдена!");
            return NotFound("Категория не найдена!");
        }

        return Ok(category);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);
        if (categories == null)
        {
            Logger.LogWarning("Не найдено ни одной категории");
            return NotFound("Категории не найдены!");
        }

        return Ok(categories);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateCategoryDto categoryDto,
        CancellationToken cancellationToken)
    {
        var id = await _categoryService.CreateAsync(categoryDto, cancellationToken);
        if (id == null)
        {
            Logger.LogError("Не удалось добавить категорию с уже существующим названием!");
            return BadRequest("Категория с таким названием уже существует");
        }
        return Ok(new { Id = id });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateAsync([FromBody] UpdateCategoryDto categoryDto,
        CancellationToken cancellationToken)
    {
        var res = await _categoryService.UpdateAsync(categoryDto, cancellationToken);
        if (!res)
        {
            Logger.LogError($"Не удалось обновить категорию {categoryDto.Id}");
            return BadRequest(new { Data = "Не удалось обновить категорию" });
        }

        return Ok("Категория успешно обновлена!");
    }

    [HttpDelete]
    [Route("{id:guid}")]
    public async Task<IActionResult> DeleteAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var res = await _categoryService.DeleteAsync(id, cancellationToken);
        if (!res)
        {
            Logger.LogError($"Не удалось удалить категорию");
            return BadRequest(new { Data = "Не удалось удалить категорию" });
        }

        return Ok("Категория успешно удалена!");
    }
}