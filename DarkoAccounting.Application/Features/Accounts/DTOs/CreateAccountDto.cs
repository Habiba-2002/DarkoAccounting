using DarkoAccounting.Domain.Enums;

namespace DarkoAccounting.Application.Features.Accounts.DTOs;

public class CreateAccountDto
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public AccountType Type { get; set; }

    public Guid? ParentId { get; set; }

    public bool AllowPosting { get; set; } = true;
}