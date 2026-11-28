using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> HasActiveEmployeesAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(Department Department, int EmployeeCount)>> GetAllWithEmployeeCountAsync(CancellationToken cancellationToken = default);
    Task<(Department Department, int EmployeeCount)?> GetByIdWithEmployeeCountAsync(Guid id, CancellationToken cancellationToken = default);
}
