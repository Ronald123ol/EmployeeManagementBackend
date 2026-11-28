using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Services;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Queries.GetEmployeePayroll;

public sealed class GetEmployeePayrollQueryHandler : IRequestHandler<GetEmployeePayrollQuery, Result<EmployeePayrollDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeePayrollQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmployeePayrollDto>> Handle(GetEmployeePayrollQuery request, CancellationToken cancellationToken)
    {
        Employee? employee = await _unitOfWork.Employees.GetByIdWithDepartmentAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return Error.NotFound("Employee.NotFound", $"No se encontró el empleado con Id '{request.EmployeeId}'.");
        }

        Result<PayrollBreakdown> payrollResult = DominicanPayrollCalculator.CalculateMonthlyPayroll(employee.MonthlyGrossSalary);
        if (payrollResult.IsFailure)
        {
            return payrollResult.Error;
        }

        return new EmployeePayrollDto(
            EmployeeId: employee.Id,
            FullName: employee.FullName,
            DominicanId: employee.DominicanId.Formatted,
            Position: employee.Position,
            DepartmentName: employee.Department?.Name ?? string.Empty,
            Status: employee.Status,
            StatusDescription: employee.Status.GetDisplayName(),
            Payroll: payrollResult.Value);
    }
}
