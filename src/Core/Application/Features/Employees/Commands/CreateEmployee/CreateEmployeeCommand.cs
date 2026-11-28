using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Commands.CreateEmployee;

public sealed record CreateEmployeeCommand(
    string FirstName,
    string LastName,
    string DominicanId,
    string Email,
    string PhoneNumber,
    string Position,
    Guid DepartmentId,
    decimal MonthlyGrossSalary,
    ContractType ContractType,
    DominicanProvince Province,
    DateOnly HireDate) : IRequest<Result<EmployeeDto>>;
