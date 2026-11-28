using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs.Employees;

public sealed record EmployeeDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string DominicanId,
    string Email,
    string PhoneNumber,
    string Position,
    Guid DepartmentId,
    string DepartmentCode,
    string DepartmentName,
    decimal MonthlyGrossSalary,
    ContractType ContractType,
    string ContractTypeDescription,
    DominicanProvince Province,
    string ProvinceDescription,
    DateOnly HireDate,
    EmployeeStatus Status,
    string StatusDescription,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    public static EmployeeDto FromEntity(Employee employee, Department? departmentOverride = null)
    {
        Department? dept = departmentOverride ?? employee.Department;

        return new EmployeeDto(
            Id: employee.Id,
            FirstName: employee.FirstName,
            LastName: employee.LastName,
            FullName: employee.FullName,
            DominicanId: employee.DominicanId.Formatted,
            Email: employee.Email,
            PhoneNumber: employee.PhoneNumber,
            Position: employee.Position,
            DepartmentId: employee.DepartmentId,
            DepartmentCode: dept?.Code ?? string.Empty,
            DepartmentName: dept?.Name ?? string.Empty,
            MonthlyGrossSalary: employee.MonthlyGrossSalary,
            ContractType: employee.ContractType,
            ContractTypeDescription: employee.ContractType.GetDisplayName(),
            Province: employee.Province,
            ProvinceDescription: employee.Province.GetDisplayName(),
            HireDate: employee.HireDate,
            Status: employee.Status,
            StatusDescription: employee.Status.GetDisplayName(),
            CreatedAtUtc: employee.CreatedAtUtc,
            UpdatedAtUtc: employee.UpdatedAtUtc);
    }
}
