using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Commands.UpdateEmployee;

public sealed class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Result<EmployeeDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmployeeDto>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        Employee? employee = await _unitOfWork.Employees.GetByIdAsync(request.Id, cancellationToken);
        if (employee is null)
        {
            return Error.NotFound("Employee.NotFound", $"No se encontró el empleado con Id '{request.Id}'.");
        }

        Department? department = await _unitOfWork.Departments.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null || !department.IsActive)
        {
            return Error.NotFound(
                "Employee.DepartmentNotFound",
                "El departamento especificado no existe o se encuentra inactivo.");
        }

        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await _unitOfWork.Employees.ExistsByEmailAsync(normalizedEmail, request.Id, cancellationToken))
        {
            return Error.Conflict(
                "Employee.DuplicateEmail",
                $"Ya existe otro empleado registrado con el correo '{normalizedEmail}'.");
        }

        Result updateResult = employee.Update(
            request.FirstName,
            request.LastName,
            normalizedEmail,
            request.PhoneNumber,
            request.Position,
            request.DepartmentId,
            request.MonthlyGrossSalary,
            request.ContractType,
            request.Province,
            request.HireDate,
            request.Status);

        if (updateResult.IsFailure)
        {
            return updateResult.Error;
        }

        _unitOfWork.Employees.Update(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return EmployeeDto.FromEntity(employee, department);
    }
}
