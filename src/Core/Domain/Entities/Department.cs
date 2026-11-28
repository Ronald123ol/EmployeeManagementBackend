using EmployeeManagement.Domain.Common;

namespace EmployeeManagement.Domain.Entities;

public sealed class Department : AuditableEntity
{
    private readonly List<Employee> _employees = [];

    private Department()
    {
    }

    private Department(string code, string name, string? description)
    {
        Code = code;
        Name = name;
        Description = description;
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public IReadOnlyCollection<Employee> Employees => _employees.AsReadOnly();

    public static Result<Department> Create(string code, string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Error.Validation("Department.CodeRequired", "El código del departamento es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation("Department.NameRequired", "El nombre del departamento es obligatorio.");
        }

        string normalizedCode = code.Trim().ToUpperInvariant();
        if (normalizedCode.Length is < 2 or > 15)
        {
            return Error.Validation("Department.InvalidCodeLength", "El código del departamento debe tener entre 2 y 15 caracteres.");
        }

        return new Department(
            normalizedCode,
            name.Trim(),
            string.IsNullOrWhiteSpace(description) ? null : description.Trim());
    }

    public Result Update(string code, string name, string? description, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Error.Validation("Department.CodeRequired", "El código del departamento es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation("Department.NameRequired", "El nombre del departamento es obligatorio.");
        }

        string normalizedCode = code.Trim().ToUpperInvariant();
        if (normalizedCode.Length is < 2 or > 15)
        {
            return Error.Validation("Department.InvalidCodeLength", "El código del departamento debe tener entre 2 y 15 caracteres.");
        }

        Code = normalizedCode;
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        IsActive = isActive;

        return Result.Success();
    }
}
