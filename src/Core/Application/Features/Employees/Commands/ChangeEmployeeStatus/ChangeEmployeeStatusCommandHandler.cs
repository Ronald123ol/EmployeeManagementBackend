using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Commands.ChangeEmployeeStatus;

public sealed class ChangeEmployeeStatusCommandHandler : IRequestHandler<ChangeEmployeeStatusCommand, Result<EmployeeDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public ChangeEmployeeStatusCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmployeeDto>> Handle(ChangeEmployeeStatusCommand request, CancellationToken cancellationToken)
    {
        Employee? employee = await _unitOfWork.Employees.GetByIdWithDepartmentAsync(request.Id, cancellationToken);
        if (employee is null)
        {
            return Error.NotFound("Employee.NotFound", $"No se encontró el empleado con Id '{request.Id}'.");
        }

        Result statusResult = employee.ChangeStatus(request.Status);
        if (statusResult.IsFailure)
        {
            return statusResult.Error;
        }

        _unitOfWork.Employees.Update(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return EmployeeDto.FromEntity(employee);
    }
}
