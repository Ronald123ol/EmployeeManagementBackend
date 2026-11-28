using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Wrappers;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Queries.GetEmployees;

public sealed record GetEmployeesQuery(
    string? Search = null,
    Guid? DepartmentId = null,
    DominicanProvince? Province = null,
    EmployeeStatus? Status = null,
    decimal? MinSalary = null,
    decimal? MaxSalary = null,
    string? SortBy = null,
    bool SortDescending = false,
    int PageNumber = 1,
    int PageSize = 10) : IRequest<Result<PagedResult<EmployeeDto>>>;
