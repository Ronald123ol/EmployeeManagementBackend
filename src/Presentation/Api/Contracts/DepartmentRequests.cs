namespace EmployeeManagement.Api.Contracts;

public sealed record CreateDepartmentRequest(
    string Code,
    string Name,
    string? Description);

public sealed record UpdateDepartmentRequest(
    string Code,
    string Name,
    string? Description,
    bool IsActive = true);
