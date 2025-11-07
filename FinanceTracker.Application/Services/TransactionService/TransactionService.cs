using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.DTOs.Response;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces.Repositories;

namespace FinanceTracker.Application.Services.TransactionService;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repository;

    public TransactionService(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TransactionDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var transactions = await _repository.GetAllAsync(cancellationToken);
        if (transactions == null)
            return null;

        var transactionDtos = new List<TransactionDto>();

        foreach (var t in transactions)
        {
            transactionDtos.Add(new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Description = t.Description,
                TransactionDate = t.TransactionDate,
                Category = new CategoryDto
                {
                    Id = t.Category.Id,
                    Name = t.Category.Name,
                    Type = t.Category.Type.ToString()
                }
            });
        }

        return transactionDtos;
    }

    public async Task<TransactionDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var transaction = await _repository.GetByIdAsync(id, cancellationToken);
        return transaction == null
            ? null
            : new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                Category = new CategoryDto
                {
                    Id = transaction.Category.Id,
                    Name = transaction.Category.Name,
                    Type = transaction.Category.Type.ToString()
                }
            };
    }

    public async Task<Guid> CreateAsync(CreateTransactionDto transaction, CancellationToken cancellationToken)
    {
        var transactionCreate = new Transaction(
            Guid.NewGuid(),
            transaction.Description,
            transaction.Amount,
            transaction.TransactionDate,
            transaction.CategoryId);

        return await _repository.AddAsync(transactionCreate, cancellationToken);
    }

    public async Task<bool> UpdateAsync(UpdateTransactionDto transactionDto, CancellationToken cancellationToken)
    {
        var transaction = await _repository.GetByIdAsync(transactionDto.Id, cancellationToken);
        if (transaction == null) return false;

        if (!string.IsNullOrWhiteSpace(transactionDto.Description))
            transaction.UpdateDescription(transactionDto.Description);
        if (transactionDto.Amount != null)
            transaction.UpdateAmount(transactionDto.Amount.Value);
        if (transactionDto.CategoryId != null)
            transaction.UpdateCategory(transactionDto.CategoryId.Value);

        return await _repository.UpdateAsync(transaction, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken);
}