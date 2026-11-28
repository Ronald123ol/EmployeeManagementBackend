using EmployeeManagement.Api.Contracts;
using EmployeeManagement.Api.Extensions;
using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Features.Employees.Commands.ChangeEmployeeStatus;
using EmployeeManagement.Application.Features.Employees.Commands.CreateEmployee;
using EmployeeManagement.Application.Features.Employees.Commands.DeleteEmployee;
using EmployeeManagement.Application.Features.Employees.Commands.UpdateEmployee;
using EmployeeManagement.Application.Features.Employees.Queries.GetEmployeeById;
using EmployeeManagement.Application.Features.Employees.Queries.GetEmployeePayroll;
using EmployeeManagement.Application.Features.Employees.Queries.GetEmployees;
using EmployeeManagement.Application.Features.Employees.Queries.GetEmployeeStatistics;
using EmployeeManagement.Application.Wrappers;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

/// <summary>
/// Gestión integral de empleados en República Dominicana.
/// </summary>
[ApiController]
[Route("api/employees")]
[Produces("application/json")]
public sealed class EmployeesController : ControllerBase
{
    private readonly ISender _sender;

    public EmployeesController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Consulta paginada de empleados con búsqueda y filtros por departamento, provincia RD, estado y rango salarial.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] string? search = null,
        [FromQuery] Guid? departmentId = null,
        [FromQuery] DominicanProvince? province = null,
        [FromQuery] EmployeeStatus? status = null,
        [FromQuery] decimal? minSalary = null,
        [FromQuery] decimal? maxSalary = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetEmployeesQuery(
            search,
            departmentId,
            province,
            status,
            minSalary,
            maxSalary,
            sortBy,
            sortDescending,
            pageNumber,
            pageSize);

        Result<PagedResult<EmployeeDto>> result = await _sender.Send(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Obtiene estadísticas ejecutivas de empleados y masa salarial agrupadas por departamento y provincia de RD.
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(EmployeeStatisticsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatistics(CancellationToken cancellationToken)
    {
        Result<EmployeeStatisticsDto> result = await _sender.Send(new GetEmployeeStatisticsQuery(), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Obtiene el detalle de un empleado por su identificador único.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        Result<EmployeeDto> result = await _sender.Send(new GetEmployeeByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Calcula el resumen de nómina mensual de República Dominicana (AFP, SFS, ISR DGII y salario neto) para un empleado.
    /// </summary>
    [HttpGet("{id:guid}/payroll-summary")]
    [ProducesResponseType(typeof(EmployeePayrollDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayrollSummary(Guid id, CancellationToken cancellationToken)
    {
        Result<EmployeePayrollDto> result = await _sender.Send(new GetEmployeePayrollQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Registra un nuevo empleado validando su cédula dominicana (módulo 10), teléfono RD y departamento.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeCommand(
            request.FirstName,
            request.LastName,
            request.DominicanId,
            request.Email,
            request.PhoneNumber,
            request.Position,
            request.DepartmentId,
            request.MonthlyGrossSalary,
            request.ContractType,
            request.Province,
            request.HireDate);

        Result<EmployeeDto> result = await _sender.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Actualiza los datos laborales y salariales de un empleado existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateEmployeeCommand(
            id,
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.Position,
            request.DepartmentId,
            request.MonthlyGrossSalary,
            request.ContractType,
            request.Province,
            request.HireDate,
            request.Status);

        Result<EmployeeDto> result = await _sender.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Cambia el estado laboral del empleado (Active, Vacation, OnLeave, Terminated).
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeEmployeeStatusRequest request,
        CancellationToken cancellationToken)
    {
        Result<EmployeeDto> result = await _sender.Send(
            new ChangeEmployeeStatusCommand(id, request.Status),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Realiza el borrado lógico (soft delete) de un empleado.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        Result result = await _sender.Send(new DeleteEmployeeCommand(id), cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblemResult(HttpContext);
    }
}
