using EmployeeManagement.Domain.Common;

namespace EmployeeManagement.Domain.Services;

public static class DominicanPayrollCalculator
{
    public static Result<PayrollBreakdown> CalculateMonthlyPayroll(decimal monthlyGrossSalary)
    {
        if (monthlyGrossSalary <= 0)
        {
            return Error.Validation(
                "Payroll.InvalidGrossSalary",
                "El salario bruto mensual debe ser mayor que cero para calcular la nómina.");
        }

        decimal normalizedGross = decimal.Round(monthlyGrossSalary, 2, MidpointRounding.AwayFromZero);

        decimal afpQuotableBase = Math.Min(normalizedGross, DominicanPayrollRates.AfpMaxQuotableSalary);
        decimal sfsQuotableBase = Math.Min(normalizedGross, DominicanPayrollRates.SfsMaxQuotableSalary);

        decimal afpDeduction = decimal.Round(
            afpQuotableBase * DominicanPayrollRates.AfpEmployeeRate,
            2,
            MidpointRounding.AwayFromZero);

        decimal sfsDeduction = decimal.Round(
            sfsQuotableBase * DominicanPayrollRates.SfsEmployeeRate,
            2,
            MidpointRounding.AwayFromZero);

        decimal taxableMonthlyIncome = normalizedGross - afpDeduction - sfsDeduction;
        decimal taxableAnnualIncome = taxableMonthlyIncome * 12m;

        (decimal rawAnnualIsr, string bracketDescription) = CalculateAnnualIsr(taxableAnnualIncome);

        decimal annualIsr = decimal.Round(rawAnnualIsr, 2, MidpointRounding.AwayFromZero);
        decimal monthlyIsr = decimal.Round(annualIsr / 12m, 2, MidpointRounding.AwayFromZero);

        decimal totalDeductions = afpDeduction + sfsDeduction + monthlyIsr;
        decimal monthlyNetSalary = normalizedGross - totalDeductions;
        decimal christmasBonusProvision = decimal.Round(normalizedGross / 12m, 2, MidpointRounding.AwayFromZero);

        return new PayrollBreakdown(
            Currency: DominicanPayrollRates.Currency,
            MonthlyGrossSalary: normalizedGross,
            AfpDeduction: afpDeduction,
            SfsDeduction: sfsDeduction,
            TaxableMonthlyIncome: taxableMonthlyIncome,
            TaxableAnnualIncome: taxableAnnualIncome,
            AnnualIsr: annualIsr,
            MonthlyIsr: monthlyIsr,
            IsrBracketDescription: bracketDescription,
            TotalMonthlyDeductions: totalDeductions,
            MonthlyNetSalary: monthlyNetSalary,
            MonthlyChristmasBonusProvision: christmasBonusProvision);
    }

    private static (decimal AnnualIsr, string BracketDescription) CalculateAnnualIsr(decimal taxableAnnualIncome)
    {
        if (taxableAnnualIncome <= DominicanPayrollRates.IsrExemptAnnualLimit)
        {
            return (0m, "Exento (hasta RD$ 416,220.00 anuales)");
        }

        if (taxableAnnualIncome <= DominicanPayrollRates.IsrBracket1AnnualLimit)
        {
            decimal excess = taxableAnnualIncome - DominicanPayrollRates.IsrExemptAnnualLimit;
            return (
                excess * DominicanPayrollRates.IsrBracket1Rate,
                "15% del excedente sobre RD$ 416,220.01 anuales");
        }

        if (taxableAnnualIncome <= DominicanPayrollRates.IsrBracket2AnnualLimit)
        {
            decimal excess = taxableAnnualIncome - DominicanPayrollRates.IsrBracket1AnnualLimit;
            return (
                DominicanPayrollRates.IsrBracket2FixedFee + (excess * DominicanPayrollRates.IsrBracket2Rate),
                "RD$ 31,216.00 + 20% del excedente sobre RD$ 624,329.01 anuales");
        }

        decimal topExcess = taxableAnnualIncome - DominicanPayrollRates.IsrBracket2AnnualLimit;
        return (
            DominicanPayrollRates.IsrBracket3FixedFee + (topExcess * DominicanPayrollRates.IsrBracket3Rate),
            "RD$ 79,776.00 + 25% del excedente sobre RD$ 867,123.01 anuales");
    }
}
