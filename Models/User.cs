using System.ComponentModel.DataAnnotations;

namespace UserManagementApi.Models;

public sealed record User(Guid Id, string Name, string Email, DateTimeOffset CreatedAt);

public sealed class UserRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; init; } = "";

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = "";
}
