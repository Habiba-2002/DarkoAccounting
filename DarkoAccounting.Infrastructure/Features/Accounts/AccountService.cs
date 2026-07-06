using DarkoAccounting.Application.Features.Accounts.DTOs;
using DarkoAccounting.Application.Features.Accounts.Interfaces;
using DarkoAccounting.Domain.Entities;
using DarkoAccounting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DarkoAccounting.Infrastructure.Features.Accounts;

public class AccountService : IAccountService
{
    private readonly DarkoAccountingDbContext _context;

    public AccountService(DarkoAccountingDbContext context)
    {
        _context = context;
    }

    public async Task<List<AccountDto>> GetAllAsync()
    {
        return await _context.Accounts
            .OrderBy(a => a.Code)
            .Select(a => new AccountDto
            {
                Id = a.Id,
                Code = a.Code,
                Name = a.Name,
                Type = a.Type.ToString(),
                AllowPosting = a.AllowPosting,
                IsActive = a.IsActive
            })
            .ToListAsync();
    }

    public async Task<AccountDto?> GetByIdAsync(Guid id)
    {
        return await _context.Accounts
            .Where(a => a.Id == id)
            .Select(a => new AccountDto
            {
                Id = a.Id,
                Code = a.Code,
                Name = a.Name,
                Type = a.Type.ToString(),
                AllowPosting = a.AllowPosting,
                IsActive = a.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Guid> CreateAsync(CreateAccountDto dto)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            Code = dto.Code,
            Name = dto.Name,
            Type = dto.Type,
            ParentId = dto.ParentId,
            AllowPosting = dto.AllowPosting,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Accounts.Add(account);

        await _context.SaveChangesAsync();

        return account.Id;
    }

    public async Task UpdateAsync(Guid id, CreateAccountDto dto)
    {
        var account = await _context.Accounts.FindAsync(id);

        if (account is null)
            throw new InvalidOperationException("Account was not found.");

        account.Code = dto.Code;
        account.Name = dto.Name;
        account.Type = dto.Type;
        account.ParentId = dto.ParentId;
        account.AllowPosting = dto.AllowPosting;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var account = await _context.Accounts.FindAsync(id);

        if (account is null)
            return;

        account.IsActive = false;

        await _context.SaveChangesAsync();
    }
}