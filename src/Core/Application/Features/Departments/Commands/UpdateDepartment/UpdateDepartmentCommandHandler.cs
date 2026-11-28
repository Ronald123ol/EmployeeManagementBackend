using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Commands.UpdateDepartment;

public sealed class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDepartmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DepartmentDto>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        Department? department = await _unitOfWork.Departments.GetByIdAsync(request.Id, cancellationToken);
        if (department is null)
        {
            return Error.NotFound("Department.NotFound", $"No se encontró el departamento con Id '{request.Id}'.");
        }

        string normalizedCode = request.Code.Trim().ToUpperInvariant();
        if (await _unitOfWork.Departments.ExistsByCodeAsync(normalizedCode, request.Id, cancellationToken))
        {
            return Error.Conflict(
                "Department.DuplicateCode",
                $"Ya existe otro departamento con el código '{normalizedCode}'.");
        }

        Result updateResult = department.Update(normalizedCode, request.Name, request.Description, request.IsActive);
        if (updateResult.IsFailure)
        {
            return updateResult.Error;
        }

        _unitOfWork.Departments.Update(department);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var withCount = await _unitOfWork.Departments.GetByIdWithEmployeeCountAsync(department.Id, cancellationToken);
        return DepartmentDto.FromEntity(department, withCount?.EmployeeCount ?? 0);
    }
}
