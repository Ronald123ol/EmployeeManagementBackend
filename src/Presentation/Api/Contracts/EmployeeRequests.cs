using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Api.Contracts;

public sealed record CreateEmployeeRequest(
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
    DateOnly HireDate);

public sealed record UpdateEmployeeRequest(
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
    EmployeeStatus Status);

public sealed record ChangeEmployeeStatusRequest(EmployeeStatus Status);
