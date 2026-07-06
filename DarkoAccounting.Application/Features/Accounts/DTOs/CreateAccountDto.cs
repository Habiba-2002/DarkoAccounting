using System.ComponentModel.DataAnnotations;
using DarkoAccounting.Domain.Enums;

namespace DarkoAccounting.Application.Features.Accounts.DTOs;

public class CreateAccountDto
{
    [Required]
    public string Code { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public AccountType Type { get; set; }

    public Guid? ParentId { get; set; }

    public bool AllowPosting { get; set; } = true;
}