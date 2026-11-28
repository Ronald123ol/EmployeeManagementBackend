namespace EmployeeManagement.Domain.Services;

public static class DominicanPayrollRates
{
    public const string Currency = "DOP";
    public const decimal AfpEmployeeRate = 0.0287m;
    public const decimal SfsEmployeeRate = 0.0304m;
    public const decimal QuotableMinimumWage = 19_352.50m;
    public const decimal SfsMaxQuotableSalary = QuotableMinimumWage * 10m;
    public const decimal AfpMaxQuotableSalary = QuotableMinimumWage * 20m;

    public const decimal IsrExemptAnnualLimit = 416_220.00m;
    public const decimal IsrBracket1AnnualLimit = 624_329.00m;
    public const decimal IsrBracket2AnnualLimit = 867_123.00m;

    public const decimal IsrBracket1Rate = 0.15m;
    public const decimal IsrBracket2Rate = 0.20m;
    public const decimal IsrBracket3Rate = 0.25m;

    public const decimal IsrBracket2FixedFee = 31_216.00m;
    public const decimal IsrBracket3FixedFee = 79_776.00m;
}
