using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Commands.DeleteDepartment;

public sealed class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDepartmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        Department? department = await _unitOfWork.Departments.GetByIdAsync(request.Id, cancellationToken);
        if (department is null)
        {
            return Error.NotFound("Department.NotFound", $"No se encontró el departamento con Id '{request.Id}'.");
        }

        if (await _unitOfWork.Departments.HasActiveEmployeesAsync(request.Id, cancellationToken))
        {
            return Error.Conflict(
                "Department.HasActiveEmployees",
                "No se puede eliminar un departamento que todavía tiene empleados asociados.");
        }

        department.SoftDelete(DateTime.UtcNow);
        _unitOfWork.Departments.Update(department);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
