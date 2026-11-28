using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Services;

namespace EmployeeManagement.Application.DTOs.Employees;

public sealed record EmployeePayrollDto(
    Guid EmployeeId,
    string FullName,
    string DominicanId,
    string Position,
    string DepartmentName,
    EmployeeStatus Status,
    string StatusDescription,
    PayrollBreakdown Payroll);
