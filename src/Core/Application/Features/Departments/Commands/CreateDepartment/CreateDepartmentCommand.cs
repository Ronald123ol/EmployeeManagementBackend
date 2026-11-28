using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;

public sealed record CreateDepartmentCommand(
    string Code,
    string Name,
    string? Description) : IRequest<Result<DepartmentDto>>;
