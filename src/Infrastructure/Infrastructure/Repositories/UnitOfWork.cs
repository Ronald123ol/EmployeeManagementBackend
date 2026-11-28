using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure.Contexts;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(
        ApplicationDbContext context,
        IDepartmentRepository departmentRepository,
        IEmployeeRepository employeeRepository)
    {
        _context = context;
        Departments = departmentRepository;
        Employees = employeeRepository;
    }

    public IDepartmentRepository Departments { get; }
    public IEmployeeRepository Employees { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
