using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Services;
using MediatR;

namespace EmployeeManagement.Application.Features.Payroll.Queries.SimulatePayroll;

public sealed class SimulatePayrollQueryHandler : IRequestHandler<SimulatePayrollQuery, Result<PayrollBreakdown>>
{
    public Task<Result<PayrollBreakdown>> Handle(SimulatePayrollQuery request, CancellationToken cancellationToken)
    {
        Result<PayrollBreakdown> breakdown = DominicanPayrollCalculator.CalculateMonthlyPayroll(request.MonthlyGrossSalary);
        return Task.FromResult(breakdown);
    }
}
