using FluentValidation;

namespace EmployeeManagement.Application.Features.Payroll.Queries.SimulatePayroll;

public sealed class SimulatePayrollQueryValidator : AbstractValidator<SimulatePayrollQuery>
{
    public SimulatePayrollQueryValidator()
    {
        RuleFor(x => x.MonthlyGrossSalary)
            .GreaterThan(0).WithMessage("El salario bruto mensual a simular debe ser mayor que RD$ 0.00.")
            .LessThanOrEqualTo(10_000_000m).WithMessage("El salario bruto mensual excede el límite permitido para simulación.");
    }
}
