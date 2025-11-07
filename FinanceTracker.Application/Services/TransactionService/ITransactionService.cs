using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Request;
using FinanceTracker.Application.DTOs.Response;

namespace FinanceTracker.Application.Services.TransactionService;

public interface ITransactionService
{
    public Task<IEnumerable<TransactionDto>> GetAllAsync(CancellationToken cancellationToken);
    public Task<TransactionDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<Guid> CreateAsync(CreateTransactionDto transaction, CancellationToken cancellationToken);
    public Task<bool> UpdateAsync(UpdateTransactionDto transactionDto, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}