using DarkoAccounting.Domain.Entities;
using DarkoAccounting.Domain.Enums;

namespace DarkoAccounting.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(DarkoAccountingDbContext context)
    {
        if (context.Accounts.Any())
            return;

        var accounts = new List<Account>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Code = "1000",
                Name = "Assets",
                Type = AccountType.Asset,
                AllowPosting = false
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "1100",
                Name = "Cash",
                Type = AccountType.Asset
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "1200",
                Name = "Bank",
                Type = AccountType.Asset
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "2000",
                Name = "Liabilities",
                Type = AccountType.Liability,
                AllowPosting = false
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "3000",
                Name = "Equity",
                Type = AccountType.Equity
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "4000",
                Name = "Revenue",
                Type = AccountType.Revenue
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "5000",
                Name = "Expenses",
                Type = AccountType.Expense
            }
        };

        context.Accounts.AddRange(accounts);

        await context.SaveChangesAsync();
    }
}