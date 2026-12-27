namespace demo_gh300.Models;

public sealed class Employee
{
    public int Id { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Email { get; set; }

    public required string Department { get; set; }

    public required string JobTitle { get; set; }

    public DateOnly HireDate { get; set; }
}
