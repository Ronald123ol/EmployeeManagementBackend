namespace EmployeeManagement.Application.Interfaces;

public interface IUnitOfWork
{
    IDepartmentRepository Departments { get; }
    IEmployeeRepository Employees { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
