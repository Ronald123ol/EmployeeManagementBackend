using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Commands.UpdateEmployee;

public sealed record UpdateEmployeeCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Position,
    Guid DepartmentId,
    decimal MonthlyGrossSalary,
    ContractType ContractType,
    DominicanProvince Province,
    DateOnly HireDate,
    EmployeeStatus Status) : IRequest<Result<EmployeeDto>>;
