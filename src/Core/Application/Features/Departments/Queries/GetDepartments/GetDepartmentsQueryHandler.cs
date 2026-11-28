using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Queries.GetDepartments;

public sealed class GetDepartmentsQueryHandler : IRequestHandler<GetDepartmentsQuery, Result<IReadOnlyList<DepartmentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDepartmentsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<DepartmentDto>>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Departments.GetAllWithEmployeeCountAsync(cancellationToken);

        IReadOnlyList<DepartmentDto> dtos = items
            .Select(x => DepartmentDto.FromEntity(x.Department, x.EmployeeCount))
            .ToList();

        return Result.Success(dtos);
    }
}
