using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.DTOs.Departments;

public sealed record DepartmentDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    int EmployeeCount,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    public static DepartmentDto FromEntity(Department department, int employeeCount = 0) =>
        new(
            department.Id,
            department.Code,
            department.Name,
            department.Description,
            department.IsActive,
            employeeCount,
            department.CreatedAtUtc,
            department.UpdatedAtUtc);
}
