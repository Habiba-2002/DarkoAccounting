namespace DarkoAccounting.Application.Features.Accounts.DTOs;

public class AccountDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool AllowPosting { get; set; }

    public bool IsActive { get; set; }
}