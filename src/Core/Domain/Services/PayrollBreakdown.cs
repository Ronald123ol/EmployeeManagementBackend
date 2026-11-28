namespace EmployeeManagement.Domain.Services;

public sealed record PayrollBreakdown(
    string Currency,
    decimal MonthlyGrossSalary,
    decimal AfpDeduction,
    decimal SfsDeduction,
    decimal TaxableMonthlyIncome,
    decimal TaxableAnnualIncome,
    decimal AnnualIsr,
    decimal MonthlyIsr,
    string IsrBracketDescription,
    decimal TotalMonthlyDeductions,
    decimal MonthlyNetSalary,
    decimal MonthlyChristmasBonusProvision);
