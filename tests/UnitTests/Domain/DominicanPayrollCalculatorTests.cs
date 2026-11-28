using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Services;

namespace EmployeeManagement.UnitTests.Domain;

public sealed class DominicanPayrollCalculatorTests
{
    [Fact]
    public void CalculateMonthlyPayroll_WithExemptSalary_ReturnsZeroIsr()
    {
        Result<PayrollBreakdown> result = DominicanPayrollCalculator.CalculateMonthlyPayroll(30_000m);

        Assert.True(result.IsSuccess);
        PayrollBreakdown breakdown = result.Value;

        Assert.Equal(861.00m, breakdown.AfpDeduction);
        Assert.Equal(912.00m, breakdown.SfsDeduction);
        Assert.Equal(0.00m, breakdown.MonthlyIsr);
        Assert.Equal(1_773.00m, breakdown.TotalMonthlyDeductions);
        Assert.Equal(28_227.00m, breakdown.MonthlyNetSalary);
        Assert.Equal(2_500.00m, breakdown.MonthlyChristmasBonusProvision);
    }

    [Fact]
    public void CalculateMonthlyPayroll_WithBracket1Salary_Calculates15PercentIsr()
    {
        Result<PayrollBreakdown> result = DominicanPayrollCalculator.CalculateMonthlyPayroll(45_000m);

        Assert.True(result.IsSuccess);
        PayrollBreakdown breakdown = result.Value;

        Assert.Equal(1_291.50m, breakdown.AfpDeduction);
        Assert.Equal(1_368.00m, breakdown.SfsDeduction);
        Assert.Equal(1_148.33m, breakdown.MonthlyIsr);
        Assert.Equal(41_192.17m, breakdown.MonthlyNetSalary);
    }

    [Fact]
    public void CalculateMonthlyPayroll_WithBracket2Salary_Calculates20PercentIsr()
    {
        Result<PayrollBreakdown> result = DominicanPayrollCalculator.CalculateMonthlyPayroll(65_000m);

        Assert.True(result.IsSuccess);
        PayrollBreakdown breakdown = result.Value;

        Assert.Equal(1_865.50m, breakdown.AfpDeduction);
        Assert.Equal(1_976.00m, breakdown.SfsDeduction);
        Assert.Equal(4_427.55m, breakdown.MonthlyIsr);
    }

    [Fact]
    public void CalculateMonthlyPayroll_AboveSfsCap_CapsSfsAtTenMinimumWages()
    {
        Result<PayrollBreakdown> result = DominicanPayrollCalculator.CalculateMonthlyPayroll(250_000m);

        Assert.True(result.IsSuccess);
        PayrollBreakdown breakdown = result.Value;

        Assert.Equal(5_883.16m, breakdown.SfsDeduction);
        Assert.Equal(7_175.00m, breakdown.AfpDeduction);
        Assert.True(breakdown.MonthlyIsr > 0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-15000)]
    public void CalculateMonthlyPayroll_WithNonPositiveSalary_ReturnsValidationError(decimal invalidSalary)
    {
        Result<PayrollBreakdown> result = DominicanPayrollCalculator.CalculateMonthlyPayroll(invalidSalary);

        Assert.True(result.IsFailure);
        Assert.Equal("Payroll.InvalidGrossSalary", result.Error.Code);
    }
}
