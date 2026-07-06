using DarkoAccounting.Domain.Enums;

namespace DarkoAccounting.Domain.Entities;

public class Account
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public AccountType Type { get; set; }

    public Guid? ParentId { get; set; }

    public Account? Parent { get; set; }

    public ICollection<Account> Children { get; set; } = new List<Account>();

    public bool AllowPosting { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}