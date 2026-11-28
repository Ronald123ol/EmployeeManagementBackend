using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
{
    public DepartmentRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Department?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        string normalized = code.Trim().ToUpperInvariant();
        return await DbSet.FirstOrDefaultAsync(d => d.Code == normalized, cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        string normalized = code.Trim().ToUpperInvariant();
        return await DbSet.AnyAsync(
            d => d.Code == normalized && (!excludeId.HasValue || d.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<bool> HasActiveEmployeesAsync(Guid departmentId, CancellationToken cancellationToken = default) =>
        await Context.Employees.AnyAsync(e => e.DepartmentId == departmentId, cancellationToken);

    public async Task<IReadOnlyList<(Department Department, int EmployeeCount)>> GetAllWithEmployeeCountAsync(
        CancellationToken cancellationToken = default)
    {
        var results = await DbSet
            .AsNoTracking()
            .OrderBy(d => d.Code)
            .Select(d => new
            {
                Department = d,
                EmployeeCount = d.Employees.Count()
            })
            .ToListAsync(cancellationToken);

        return results.Select(x => (x.Department, x.EmployeeCount)).ToList();
    }

    public async Task<(Department Department, int EmployeeCount)?> GetByIdWithEmployeeCountAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await DbSet
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new
            {
                Department = d,
                EmployeeCount = d.Employees.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return result is null ? null : (result.Department, result.EmployeeCount);
    }
}
