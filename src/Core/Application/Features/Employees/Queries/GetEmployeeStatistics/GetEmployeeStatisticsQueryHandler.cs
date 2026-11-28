using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Services;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Queries.GetEmployeeStatistics;

public sealed class GetEmployeeStatisticsQueryHandler : IRequestHandler<GetEmployeeStatisticsQuery, Result<EmployeeStatisticsDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeeStatisticsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmployeeStatisticsDto>> Handle(GetEmployeeStatisticsQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Employee> employees = await _unitOfWork.Employees.GetAllWithDepartmentAsync(cancellationToken);

        List<Employee> activeWorkforce = employees
            .Where(e => e.Status != EmployeeStatus.Terminated)
            .ToList();

        decimal totalGross = activeWorkforce.Sum(e => e.MonthlyGrossSalary);
        decimal totalEstimatedNet = activeWorkforce.Sum(e =>
        {
            var breakdown = DominicanPayrollCalculator.CalculateMonthlyPayroll(e.MonthlyGrossSalary);
            return breakdown.IsSuccess ? breakdown.Value.MonthlyNetSalary : 0m;
        });

        decimal averageGross = activeWorkforce.Count > 0
            ? decimal.Round(totalGross / activeWorkforce.Count, 2, MidpointRounding.AwayFromZero)
            : 0m;

        List<DepartmentPayrollSummaryDto> byDepartment = activeWorkforce
            .GroupBy(e => new
            {
                e.DepartmentId,
                Code = e.Department?.Code ?? "N/A",
                Name = e.Department?.Name ?? "Sin Departamento"
            })
            .Select(g => new DepartmentPayrollSummaryDto(
                DepartmentId: g.Key.DepartmentId,
                DepartmentCode: g.Key.Code,
                DepartmentName: g.Key.Name,
                EmployeeCount: g.Count(),
                TotalMonthlyGrossSalary: g.Sum(x => x.MonthlyGrossSalary),
                AverageMonthlyGrossSalary: decimal.Round(g.Average(x => x.MonthlyGrossSalary), 2, MidpointRounding.AwayFromZero)))
            .OrderByDescending(x => x.TotalMonthlyGrossSalary)
            .ToList();

        List<ProvincePayrollSummaryDto> byProvince = activeWorkforce
            .GroupBy(e => e.Province)
            .Select(g => new ProvincePayrollSummaryDto(
                Province: g.Key,
                ProvinceName: g.Key.GetDisplayName(),
                EmployeeCount: g.Count(),
                TotalMonthlyGrossSalary: g.Sum(x => x.MonthlyGrossSalary)))
            .OrderByDescending(x => x.EmployeeCount)
            .ThenBy(x => x.ProvinceName)
            .ToList();

        return new EmployeeStatisticsDto(
            Currency: DominicanPayrollRates.Currency,
            TotalEmployees: employees.Count,
            ActiveEmployees: employees.Count(e => e.Status == EmployeeStatus.Active),
            VacationEmployees: employees.Count(e => e.Status == EmployeeStatus.Vacation),
            OnLeaveEmployees: employees.Count(e => e.Status == EmployeeStatus.OnLeave),
            TerminatedEmployees: employees.Count(e => e.Status == EmployeeStatus.Terminated),
            TotalActiveMonthlyGrossPayroll: totalGross,
            EstimatedActiveMonthlyNetPayroll: totalEstimatedNet,
            AverageActiveMonthlyGrossSalary: averageGross,
            ByDepartment: byDepartment,
            ByProvince: byProvince);
    }
}
