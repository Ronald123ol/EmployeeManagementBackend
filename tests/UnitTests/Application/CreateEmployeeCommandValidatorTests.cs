using EmployeeManagement.Application.Features.Employees.Commands.CreateEmployee;
using EmployeeManagement.Domain.Enums;
using FluentValidation.TestHelper;

namespace EmployeeManagement.UnitTests.Application;

public sealed class CreateEmployeeCommandValidatorTests
{
    private readonly CreateEmployeeCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidDominicanEmployee_HasNoValidationErrors()
    {
        var command = new CreateEmployeeCommand(
            FirstName: "Juan",
            LastName: "Pérez",
            DominicanId: "001-1234567-3",
            Email: "juan.perez@empresa.com.do",
            PhoneNumber: "809-555-1234",
            Position: "Desarrollador .NET",
            DepartmentId: Guid.NewGuid(),
            MonthlyGrossSalary: 75_000m,
            ContractType: ContractType.Indefinite,
            Province: DominicanProvince.DistritoNacional,
            HireDate: new DateOnly(2025, 1, 15));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithInvalidCedulaAndNonDominicanPhone_ReturnsValidationErrors()
    {
        var command = new CreateEmployeeCommand(
            FirstName: "Juan",
            LastName: "Pérez",
            DominicanId: "001-1234567-9",
            Email: "juan.perez@empresa.com.do",
            PhoneNumber: "305-555-1234",
            Position: "Desarrollador .NET",
            DepartmentId: Guid.NewGuid(),
            MonthlyGrossSalary: 75_000m,
            ContractType: ContractType.Indefinite,
            Province: DominicanProvince.DistritoNacional,
            HireDate: new DateOnly(2025, 1, 15));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DominicanId);
        result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
    }
}
