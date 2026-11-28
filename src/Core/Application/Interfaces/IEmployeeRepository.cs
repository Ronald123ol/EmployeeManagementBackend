using EmployeeManagement.Application.Parameters;
using EmployeeManagement.Application.Wrappers;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByIdWithDepartmentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByDominicanIdAsync(string normalizedDominicanId, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<PagedResult<Employee>> GetPagedAsync(EmployeeFilterParameters filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> GetAllWithDepartmentAsync(CancellationToken cancellationToken = default);
}
