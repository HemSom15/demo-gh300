using System.Net;
using System.Net.Http.Json;
using demo_gh300.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace demo_gh300.Tests;

public sealed class EmployeeApiTests
{
    [Fact]
    public async Task Employee_crud_flow_persists_changes()
    {
        using var factory = new EmployeeApiFactory();
        using var client = factory.CreateClient();

        using var createResponse = await client.PostAsJsonAsync("/api/employees", ValidEmployee());
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<Employee>();
        Assert.NotNull(created);
        Assert.Equal("jane@example.com", created.Email);

        var fetched = await client.GetFromJsonAsync<Employee>($"/api/employees/{created.Id}");
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);

        var list = await client.GetFromJsonAsync<List<Employee>>("/api/employees");
        Assert.NotNull(list);
        Assert.Single(list);

        using var updateResponse = await client.PutAsJsonAsync(
            $"/api/employees/{created.Id}",
            ValidEmployee("jane.updated@example.com"));
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        using var deleteResponse = await client.DeleteAsync($"/api/employees/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var missingResponse = await client.GetAsync($"/api/employees/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Fact]
    public async Task Invalid_employee_data_returns_validation_problem()
    {
        using var factory = new EmployeeApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/employees", new
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "not-an-email",
            Department = "Engineering",
            JobTitle = "Developer",
            HireDate = new DateOnly(2024, 1, 1)
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Email_is_unique_case_insensitively()
    {
        using var factory = new EmployeeApiFactory();
        using var client = factory.CreateClient();

        using var first = await client.PostAsJsonAsync("/api/employees", ValidEmployee());
        using var duplicate = await client.PostAsJsonAsync(
            "/api/employees",
            ValidEmployee("JANE@example.com"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task Swagger_document_is_available_in_development()
    {
        using var factory = new EmployeeApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var document = await response.Content.ReadAsStringAsync();
        Assert.Contains("/api/employees", document);
    }

    [Fact]
    public async Task Health_check_reports_database_availability()
    {
        using var factory = new EmployeeApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static EmployeeRequest ValidEmployee(string email = "jane@example.com") =>
        new()
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = email,
            Department = "Engineering",
            JobTitle = "Developer",
            HireDate = new DateOnly(2024, 1, 1)
        };

    private sealed class EmployeeApiFactory : WebApplicationFactory<Program>
    {
        private readonly string databasePath = Path.Combine(
            Path.GetTempPath(),
            $"employees-tests-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(Environments.Development);
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Employees"] = $"Data Source={databasePath}"
                }));
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing && File.Exists(databasePath))
            {
                File.Delete(databasePath);
            }
        }
    }
}
