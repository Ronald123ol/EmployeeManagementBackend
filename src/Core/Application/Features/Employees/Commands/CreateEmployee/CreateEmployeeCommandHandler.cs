using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Commands.CreateEmployee;

public sealed class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Result<EmployeeDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmployeeDto>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        Department? department = await _unitOfWork.Departments.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null || !department.IsActive)
        {
            return Error.NotFound(
                "Employee.DepartmentNotFound",
                "El departamento especificado no existe o se encuentra inactivo.");
        }

        string normalizedCedula = DominicanId.Normalize(request.DominicanId);
        if (await _unitOfWork.Employees.ExistsByDominicanIdAsync(normalizedCedula, cancellationToken: cancellationToken))
        {
            return Error.Conflict(
                "Employee.DuplicateDominicanId",
                "Ya existe un empleado registrado con esta cédula dominicana.");
        }

        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await _unitOfWork.Employees.ExistsByEmailAsync(normalizedEmail, cancellationToken: cancellationToken))
        {
            return Error.Conflict(
                "Employee.DuplicateEmail",
                $"Ya existe un empleado registrado con el correo '{normalizedEmail}'.");
        }

        Result<Employee> employeeResult = Employee.Create(
            request.FirstName,
            request.LastName,
            request.DominicanId,
            normalizedEmail,
            request.PhoneNumber,
            request.Position,
            request.DepartmentId,
            request.MonthlyGrossSalary,
            request.ContractType,
            request.Province,
            request.HireDate);

        if (employeeResult.IsFailure)
        {
            return employeeResult.Error;
        }

        await _unitOfWork.Employees.AddAsync(employeeResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return EmployeeDto.FromEntity(employeeResult.Value, department);
    }
}
