using System.ComponentModel.DataAnnotations;
using demo_gh300.Models;

namespace demo_gh300.Tests;

public sealed class EmployeeRequestTests
{
    [Fact]
    public void Valid_employee_request_passes_validation()
    {
        var request = new EmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane@example.com",
            Department = "Engineering",
            JobTitle = "Developer",
            HireDate = new DateOnly(2024, 1, 1)
        };

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Fact]
    public void Invalid_email_fails_validation()
    {
        var request = new EmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "not-an-email",
            Department = "Engineering",
            JobTitle = "Developer",
            HireDate = new DateOnly(2024, 1, 1)
        };

        var results = Validate(request);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(EmployeeRequest.Email)));
    }

    private static List<ValidationResult> Validate(EmployeeRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
        return results;
    }
}
