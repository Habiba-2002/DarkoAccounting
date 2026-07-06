using DarkoAccounting.Domain.Enums;

namespace DarkoAccounting.Domain.Entities;

public class Account
{
    public Guid Id { get; set; }

    // Account Number
    public string Code { get; set; } = string.Empty;

    // Display Name
    public string Name { get; set; } = string.Empty;

    // Asset / Liability / ...
    public AccountType Type { get; set; }

    // Parent Account
    public Guid? ParentId { get; set; }

    public Account? Parent { get; set; }

    // Child Accounts
    public ICollection<Account> Children { get; set; } = new List<Account>();

    // Can users post journal entries?
    public bool AllowPosting { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}