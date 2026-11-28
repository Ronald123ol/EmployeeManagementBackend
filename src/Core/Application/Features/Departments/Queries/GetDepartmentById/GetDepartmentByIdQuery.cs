using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Queries.GetDepartmentById;

public sealed record GetDepartmentByIdQuery(Guid Id) : IRequest<Result<DepartmentDto>>;
