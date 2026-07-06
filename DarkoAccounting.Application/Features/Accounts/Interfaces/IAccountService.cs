using DarkoAccounting.Application.Features.Accounts.DTOs;

namespace DarkoAccounting.Application.Features.Accounts.Interfaces;

public interface IAccountService
{
    Task<List<AccountDto>> GetAllAsync();

    Task<AccountDto?> GetByIdAsync(Guid id);

    Task<Guid> CreateAsync(CreateAccountDto dto);

    Task UpdateAsync(Guid id, CreateAccountDto dto);

    Task DeleteAsync(Guid id);
}