using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Services;
using MediatR;

namespace EmployeeManagement.Application.Features.Payroll.Queries.SimulatePayroll;

public sealed record SimulatePayrollQuery(decimal MonthlyGrossSalary) : IRequest<Result<PayrollBreakdown>>;
