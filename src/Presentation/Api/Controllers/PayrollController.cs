using EmployeeManagement.Api.Extensions;
using EmployeeManagement.Application.Features.Payroll.Queries.SimulatePayroll;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

/// <summary>
/// Simulador y consulta de tasas legales de nómina de República Dominicana (TSS y DGII).
/// </summary>
[ApiController]
[Route("api/payroll")]
[Produces("application/json")]
public sealed class PayrollController : ControllerBase
{
    private readonly ISender _sender;

    public PayrollController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Simula las deducciones mensuales de ley (AFP, SFS e ISR) y el salario neto para cualquier monto en RD$.
    /// </summary>
    [HttpGet("simulate")]
    [ProducesResponseType(typeof(PayrollBreakdown), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Simulate(
        [FromQuery] decimal monthlyGrossSalary,
        CancellationToken cancellationToken)
    {
        Result<PayrollBreakdown> result = await _sender.Send(
            new SimulatePayrollQuery(monthlyGrossSalary),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Devuelve las tasas y escalas vigentes configuradas para TSS (AFP/SFS) y DGII (ISR) en República Dominicana.
    /// </summary>
    [HttpGet("rates")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetRates()
    {
        return Ok(new
        {
            Currency = DominicanPayrollRates.Currency,
            Tss = new
            {
                AfpEmployeeRatePercentage = DominicanPayrollRates.AfpEmployeeRate * 100m,
                SfsEmployeeRatePercentage = DominicanPayrollRates.SfsEmployeeRate * 100m,
                QuotableMinimumWage = DominicanPayrollRates.QuotableMinimumWage,
                SfsMaxQuotableSalary = DominicanPayrollRates.SfsMaxQuotableSalary,
                AfpMaxQuotableSalary = DominicanPayrollRates.AfpMaxQuotableSalary
            },
            DgiiAnnualIsrScale = new object[]
            {
                new { Bracket = 1, UpTo = DominicanPayrollRates.IsrExemptAnnualLimit, RatePercentage = 0m, FixedFee = 0m },
                new { Bracket = 2, From = 416_220.01m, UpTo = DominicanPayrollRates.IsrBracket1AnnualLimit, RatePercentage = 15m, FixedFee = 0m },
                new { Bracket = 3, From = 624_329.01m, UpTo = DominicanPayrollRates.IsrBracket2AnnualLimit, RatePercentage = 20m, FixedFee = DominicanPayrollRates.IsrBracket2FixedFee },
                new { Bracket = 4, From = 867_123.01m, UpTo = (decimal?)null, RatePercentage = 25m, FixedFee = DominicanPayrollRates.IsrBracket3FixedFee }
            }
        });
    }
}
