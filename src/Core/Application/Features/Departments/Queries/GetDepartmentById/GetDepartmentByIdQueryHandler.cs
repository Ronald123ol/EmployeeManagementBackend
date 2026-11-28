using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Queries.GetDepartmentById;

public sealed class GetDepartmentByIdQueryHandler : IRequestHandler<GetDepartmentByIdQuery, Result<DepartmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDepartmentByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DepartmentDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Departments.GetByIdWithEmployeeCountAsync(request.Id, cancellationToken);
        if (result is null)
        {
            return Error.NotFound("Department.NotFound", $"No se encontró el departamento con Id '{request.Id}'.");
        }

        return DepartmentDto.FromEntity(result.Value.Department, result.Value.EmployeeCount);
    }
}
