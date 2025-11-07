using System;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Abstraction.Api.Base;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.Services.TransactionService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FinanceTracker.Api.Controllers;

public class TransactionController : BaseApiController
{
    private readonly ITransactionService _transactionService;

    public TransactionController(ITransactionService transactionService, ILogger<TransactionController> logger) :
        base(logger)
    {
        _transactionService = transactionService;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute]Guid id, CancellationToken cancellationToken)
    {
        var transaction = await _transactionService.GetByIdAsync(id, cancellationToken);
        if (transaction == null)
        {
            Logger.LogWarning("Транзакция не найдена!");
            return NotFound(); 
        }
            
        return Ok(transaction);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var transactions = await _transactionService.GetAllAsync(cancellationToken);
        if (transactions == null)
        {
            Logger.LogWarning("Транзакции не найдены!");
            return NotFound(); 
        }
        return Ok(transactions);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateTransactionDto transactionDto,
        CancellationToken cancellationToken)
    {
        var id = await _transactionService.CreateAsync(transactionDto, cancellationToken);
        return Ok(id);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateAsync(UpdateTransactionDto transactionDto,
        CancellationToken cancellationToken)
    {
        var res = await _transactionService.UpdateAsync(transactionDto, cancellationToken);
        if (!res)
        {
            Logger.LogError("Не удалось обновить транзакцию!");
            return BadRequest("Не удалость обновить транзакцию!");
        }
        return Ok("Транзакция успешно обновлена!");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var res = await _transactionService.DeleteAsync(id, cancellationToken);
        if (!res)
        {
            Logger.LogError("Не удалось удалить транзакцию!");
            return BadRequest("Не удалость удалить транзакцию!");
        }

        return Ok("Транзакция успешно удалена!");
    }
}