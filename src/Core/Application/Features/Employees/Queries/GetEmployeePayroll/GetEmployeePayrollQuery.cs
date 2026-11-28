using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Queries.GetEmployeePayroll;

public sealed record GetEmployeePayrollQuery(Guid EmployeeId) : IRequest<Result<EmployeePayrollDto>>;
