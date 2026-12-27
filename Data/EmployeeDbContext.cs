using demo_gh300.Models;
using Microsoft.EntityFrameworkCore;

namespace demo_gh300.Data;

public sealed class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var employee = modelBuilder.Entity<Employee>();

        employee.HasKey(item => item.Id);
        employee.Property(item => item.FirstName).HasMaxLength(100).IsRequired();
        employee.Property(item => item.LastName).HasMaxLength(100).IsRequired();
        employee.Property(item => item.Email).HasMaxLength(254).IsRequired();
        employee.Property(item => item.Department).HasMaxLength(100).IsRequired();
        employee.Property(item => item.JobTitle).HasMaxLength(100).IsRequired();
        employee.HasIndex(item => item.Email).IsUnique();
    }
}
