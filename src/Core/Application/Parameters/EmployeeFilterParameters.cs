using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.Parameters;

public sealed record EmployeeFilterParameters(
    string? SearchTerm = null,
    Guid? DepartmentId = null,
    DominicanProvince? Province = null,
    EmployeeStatus? Status = null,
    decimal? MinSalary = null,
    decimal? MaxSalary = null,
    string? SortBy = null,
    bool SortDescending = false,
    int PageNumber = 1,
    int PageSize = 10);
