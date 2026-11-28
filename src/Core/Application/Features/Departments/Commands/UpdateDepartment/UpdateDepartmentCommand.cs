using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Commands.UpdateDepartment;

public sealed record UpdateDepartmentCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive) : IRequest<Result<DepartmentDto>>;
