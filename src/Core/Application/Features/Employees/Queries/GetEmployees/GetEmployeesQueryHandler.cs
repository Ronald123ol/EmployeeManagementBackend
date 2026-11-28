using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Parameters;
using EmployeeManagement.Application.Wrappers;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Queries.GetEmployees;

public sealed class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, Result<PagedResult<EmployeeDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedResult<EmployeeDto>>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var filter = new EmployeeFilterParameters(
            SearchTerm: request.Search,
            DepartmentId: request.DepartmentId,
            Province: request.Province,
            Status: request.Status,
            MinSalary: request.MinSalary,
            MaxSalary: request.MaxSalary,
            SortBy: request.SortBy,
            SortDescending: request.SortDescending,
            PageNumber: request.PageNumber,
            PageSize: request.PageSize);

        var pagedEntities = await _unitOfWork.Employees.GetPagedAsync(filter, cancellationToken);

        IReadOnlyList<EmployeeDto> items = pagedEntities.Items
            .Select(e => EmployeeDto.FromEntity(e))
            .ToList();

        return new PagedResult<EmployeeDto>(
            items,
            pagedEntities.PageNumber,
            pagedEntities.PageSize,
            pagedEntities.TotalCount);
    }
}
