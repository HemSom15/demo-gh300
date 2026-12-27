using System.ComponentModel.DataAnnotations;

namespace demo_gh300.Models;

public sealed class EmployeeRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public required string FirstName { get; init; }

    [Required, StringLength(100, MinimumLength = 1)]
    public required string LastName { get; init; }

    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }

    [Required, StringLength(100, MinimumLength = 1)]
    public required string Department { get; init; }

    [Required, StringLength(100, MinimumLength = 1)]
    public required string JobTitle { get; init; }

    public required DateOnly HireDate { get; init; }
}
