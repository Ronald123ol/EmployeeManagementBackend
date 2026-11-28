using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;

public sealed class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateDepartmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        if (await _unitOfWork.Departments.ExistsByCodeAsync(normalizedCode, cancellationToken: cancellationToken))
        {
            return Error.Conflict(
                "Department.DuplicateCode",
                $"Ya existe un departamento registrado con el código '{normalizedCode}'.");
        }

        Result<Department> createResult = Department.Create(normalizedCode, request.Name, request.Description);
        if (createResult.IsFailure)
        {
            return createResult.Error;
        }

        await _unitOfWork.Departments.AddAsync(createResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return DepartmentDto.FromEntity(createResult.Value);
    }
}
