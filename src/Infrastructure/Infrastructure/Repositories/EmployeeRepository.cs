using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Parameters;
using EmployeeManagement.Application.Wrappers;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using EmployeeManagement.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Employee?> GetByIdWithDepartmentAsync(Guid id, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<bool> ExistsByDominicanIdAsync(
        string normalizedDominicanId,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var targetId = DominicanId.FromDatabase(normalizedDominicanId);
        return await DbSet.AnyAsync(
            e => e.DominicanId == targetId && (!excludeId.HasValue || e.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();
        return await DbSet.AnyAsync(
            e => e.Email == normalizedEmail && (!excludeId.HasValue || e.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<PagedResult<Employee>> GetPagedAsync(
        EmployeeFilterParameters filter,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Employee> query = DbSet
            .AsNoTracking()
            .Include(e => e.Department);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            string term = filter.SearchTerm.Trim();
            string normalizedDigits = DominicanId.Normalize(term);

            if (normalizedDigits.Length == 11 && normalizedDigits.All(char.IsAsciiDigit))
            {
                var exactCedula = DominicanId.FromDatabase(normalizedDigits);
                query = query.Where(e =>
                    e.DominicanId == exactCedula ||
                    e.FirstName.Contains(term) ||
                    e.LastName.Contains(term) ||
                    e.Email.Contains(term) ||
                    e.Position.Contains(term));
            }
            else
            {
                query = query.Where(e =>
                    e.FirstName.Contains(term) ||
                    e.LastName.Contains(term) ||
                    e.Email.Contains(term) ||
                    e.Position.Contains(term) ||
                    (e.Department != null && e.Department.Name.Contains(term)));
            }
        }

        if (filter.DepartmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == filter.DepartmentId.Value);
        }

        if (filter.Province.HasValue)
        {
            query = query.Where(e => e.Province == filter.Province.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(e => e.Status == filter.Status.Value);
        }

        if (filter.MinSalary.HasValue)
        {
            query = query.Where(e => e.MonthlyGrossSalary >= filter.MinSalary.Value);
        }

        if (filter.MaxSalary.HasValue)
        {
            query = query.Where(e => e.MonthlyGrossSalary <= filter.MaxSalary.Value);
        }

        int totalCount = await query.CountAsync(cancellationToken);

        query = ApplySorting(query, filter.SortBy, filter.SortDescending);

        List<Employee> items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Employee>(items, filter.PageNumber, filter.PageSize, totalCount);
    }

    public async Task<IReadOnlyList<Employee>> GetAllWithDepartmentAsync(CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .Include(e => e.Department)
            .ToListAsync(cancellationToken);

    private static IQueryable<Employee> ApplySorting(IQueryable<Employee> query, string? sortBy, bool descending)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "createdat" or "recent" or "activity" => descending
                ? query.OrderByDescending(e => e.UpdatedAtUtc ?? e.CreatedAtUtc).ThenByDescending(e => e.CreatedAtUtc).ThenBy(e => e.LastName)
                : query.OrderBy(e => e.UpdatedAtUtc ?? e.CreatedAtUtc).ThenBy(e => e.CreatedAtUtc).ThenBy(e => e.LastName),
            "firstname" or "fullname" or "name" => descending
                ? query.OrderByDescending(e => e.FirstName).ThenByDescending(e => e.LastName)
                : query.OrderBy(e => e.FirstName).ThenBy(e => e.LastName),
            "lastname" => descending
                ? query.OrderByDescending(e => e.LastName).ThenByDescending(e => e.FirstName)
                : query.OrderBy(e => e.LastName).ThenBy(e => e.FirstName),
            "dominicanid" or "cedula" => descending
                ? query.OrderByDescending(e => e.DominicanId)
                : query.OrderBy(e => e.DominicanId),
            "department" => descending
                ? query.OrderByDescending(e => e.Department!.Name)
                : query.OrderBy(e => e.Department!.Name),
            "salary" or "monthlygrosssalary" => descending
                ? query.OrderByDescending(e => e.MonthlyGrossSalary)
                : query.OrderBy(e => e.MonthlyGrossSalary),
            "hiredate" => descending
                ? query.OrderByDescending(e => e.HireDate)
                : query.OrderBy(e => e.HireDate),
            "province" => descending
                ? query.OrderByDescending(e => e.Province)
                : query.OrderBy(e => e.Province),
            "status" => descending
                ? query.OrderByDescending(e => e.Status)
                : query.OrderBy(e => e.Status),
            _ => query.OrderByDescending(e => e.UpdatedAtUtc ?? e.CreatedAtUtc).ThenByDescending(e => e.CreatedAtUtc).ThenBy(e => e.LastName)
        };
    }
}
