using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(80);

        builder.Ignore(e => e.FullName);

        builder.Property(e => e.DominicanId)
            .HasConversion(
                id => id.Value,
                value => DominicanId.FromDatabase(value))
            .HasColumnName("DominicanId")
            .HasMaxLength(11)
            .IsFixedLength()
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(e => e.DominicanId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(e => e.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(e => e.PhoneNumber)
            .IsRequired()
            .HasMaxLength(25);

        builder.Property(e => e.Position)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.MonthlyGrossSalary)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(e => e.ContractType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.Province)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.HireDate)
            .HasColumnType("date")
            .IsRequired();

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
