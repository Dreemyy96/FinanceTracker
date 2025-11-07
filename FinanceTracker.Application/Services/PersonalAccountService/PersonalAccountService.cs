using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Application.DTOs.Response;
using FinanceTracker.Core.Interfaces.Repositories;

namespace FinanceTracker.Application.Services.PersonalAccountService;

public class PersonalAccountService : IPersonalAccountService
{
    private readonly IPersonalAccountRepository _personalAccountRepository;

    public PersonalAccountService(IPersonalAccountRepository personalAccountRepository)
    {
        _personalAccountRepository = personalAccountRepository;
    }

    public async Task<PersonalAccountDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var account = await _personalAccountRepository.GetByIdAsync(id, cancellationToken);
        if (account == null) return null;

        var accountDto = new PersonalAccountDto
        {
            Id = account.Id,
            Balance = account.Balance,
            Email = account.User.Email,
            FirstName = account.User.FirstName,
            LastName = account.User.LastName,
            MiddleName = account.User.MiddleName,
            PhoneNumber = account.User.PhoneNumber
        };
        return accountDto;
    }

    public async Task<IEnumerable<PersonalAccountDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var accounts = await _personalAccountRepository.GetAllAsync(cancellationToken);
        if (!accounts.Any())
            return null;

        var accountsDto = new List<PersonalAccountDto>();

        foreach (var a in accounts)
        {
            accountsDto.Add(new PersonalAccountDto()
            {
                Id = a.Id,
                Balance = a.Balance,
                Email = a.User.Email,
                FirstName = a.User.FirstName,
                LastName = a.User.LastName,
                MiddleName = a.User.MiddleName,
                PhoneNumber = a.User.PhoneNumber
            });
        }
        return accountsDto;
    }
}