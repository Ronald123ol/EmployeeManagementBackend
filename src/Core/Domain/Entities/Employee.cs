using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Domain.Entities;

public sealed class Employee : AuditableEntity
{
    private Employee()
    {
    }

    private Employee(
        string firstName,
        string lastName,
        DominicanId dominicanId,
        string email,
        string phoneNumber,
        string position,
        Guid departmentId,
        decimal monthlyGrossSalary,
        ContractType contractType,
        DominicanProvince province,
        DateOnly hireDate)
    {
        FirstName = firstName;
        LastName = lastName;
        DominicanId = dominicanId;
        Email = email;
        PhoneNumber = phoneNumber;
        Position = position;
        DepartmentId = departmentId;
        MonthlyGrossSalary = monthlyGrossSalary;
        ContractType = contractType;
        Province = province;
        HireDate = hireDate;
        Status = EmployeeStatus.Active;
    }

    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public DominicanId DominicanId { get; private set; } = null!;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Position { get; private set; } = string.Empty;
    public Guid DepartmentId { get; private set; }
    public Department? Department { get; private set; }
    public decimal MonthlyGrossSalary { get; private set; }
    public ContractType ContractType { get; private set; }
    public DominicanProvince Province { get; private set; }
    public DateOnly HireDate { get; private set; }
    public EmployeeStatus Status { get; private set; }

    public static Result<Employee> Create(
        string firstName,
        string lastName,
        string rawDominicanId,
        string email,
        string phoneNumber,
        string position,
        Guid departmentId,
        decimal monthlyGrossSalary,
        ContractType contractType,
        DominicanProvince province,
        DateOnly hireDate)
    {
        Result<DominicanId> cedulaResult = DominicanId.Create(rawDominicanId);
        if (cedulaResult.IsFailure)
        {
            return cedulaResult.Error;
        }

        Result invariantValidation = ValidateCommonFields(
            firstName,
            lastName,
            email,
            phoneNumber,
            position,
            departmentId,
            monthlyGrossSalary);

        if (invariantValidation.IsFailure)
        {
            return invariantValidation.Error;
        }

        return new Employee(
            firstName.Trim(),
            lastName.Trim(),
            cedulaResult.Value,
            email.Trim().ToLowerInvariant(),
            phoneNumber.Trim(),
            position.Trim(),
            departmentId,
            decimal.Round(monthlyGrossSalary, 2, MidpointRounding.AwayFromZero),
            contractType,
            province,
            hireDate);
    }

    public Result Update(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string position,
        Guid departmentId,
        decimal monthlyGrossSalary,
        ContractType contractType,
        DominicanProvince province,
        DateOnly hireDate,
        EmployeeStatus status)
    {
        Result invariantValidation = ValidateCommonFields(
            firstName,
            lastName,
            email,
            phoneNumber,
            position,
            departmentId,
            monthlyGrossSalary);

        if (invariantValidation.IsFailure)
        {
            return invariantValidation.Error;
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PhoneNumber = phoneNumber.Trim();
        Position = position.Trim();
        DepartmentId = departmentId;
        MonthlyGrossSalary = decimal.Round(monthlyGrossSalary, 2, MidpointRounding.AwayFromZero);
        ContractType = contractType;
        Province = province;
        HireDate = hireDate;
        Status = status;

        return Result.Success();
    }

    public Result ChangeStatus(EmployeeStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
        {
            return Error.Validation("Employee.InvalidStatus", "El estado laboral especificado no es válido.");
        }

        Status = newStatus;
        return Result.Success();
    }

    private static Result ValidateCommonFields(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string position,
        Guid departmentId,
        decimal monthlyGrossSalary)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            return Error.Validation("Employee.FirstNameRequired", "El nombre del empleado es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return Error.Validation("Employee.LastNameRequired", "El apellido del empleado es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
        {
            return Error.Validation("Employee.InvalidEmail", "El correo electrónico del empleado no es válido.");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return Error.Validation("Employee.PhoneRequired", "El número telefónico del empleado es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(position))
        {
            return Error.Validation("Employee.PositionRequired", "El puesto o cargo del empleado es obligatorio.");
        }

        if (departmentId == Guid.Empty)
        {
            return Error.Validation("Employee.DepartmentRequired", "Debe especificar un departamento válido.");
        }

        if (monthlyGrossSalary <= 0)
        {
            return Error.Validation("Employee.InvalidSalary", "El salario bruto mensual debe ser mayor que cero (RD$).");
        }

        return Result.Success();
    }
}
