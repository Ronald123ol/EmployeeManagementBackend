using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs.Employees;

public sealed record DepartmentPayrollSummaryDto(
    Guid DepartmentId,
    string DepartmentCode,
    string DepartmentName,
    int EmployeeCount,
    decimal TotalMonthlyGrossSalary,
    decimal AverageMonthlyGrossSalary);

public sealed record ProvincePayrollSummaryDto(
    DominicanProvince Province,
    string ProvinceName,
    int EmployeeCount,
    decimal TotalMonthlyGrossSalary);

public sealed record EmployeeStatisticsDto(
    string Currency,
    int TotalEmployees,
    int ActiveEmployees,
    int VacationEmployees,
    int OnLeaveEmployees,
    int TerminatedEmployees,
    decimal TotalActiveMonthlyGrossPayroll,
    decimal EstimatedActiveMonthlyNetPayroll,
    decimal AverageActiveMonthlyGrossSalary,
    IReadOnlyList<DepartmentPayrollSummaryDto> ByDepartment,
    IReadOnlyList<ProvincePayrollSummaryDto> ByProvince);
