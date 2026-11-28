using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Queries.GetDepartments;

public sealed record GetDepartmentsQuery : IRequest<Result<IReadOnlyList<DepartmentDto>>>;
