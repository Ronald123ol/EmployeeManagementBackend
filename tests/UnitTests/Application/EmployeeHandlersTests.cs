using EmployeeManagement.Application.Features.Employees.Commands.CreateEmployee;
using EmployeeManagement.Application.Features.Employees.Queries.GetEmployeePayroll;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using NSubstitute;

namespace EmployeeManagement.UnitTests.Application;

public sealed class EmployeeHandlersTests
{
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IDepartmentRepository _departmentRepository = Substitute.For<IDepartmentRepository>();
    private readonly IEmployeeRepository _employeeRepository = Substitute.For<IEmployeeRepository>();

    public EmployeeHandlersTests()
    {
        _unitOfWork.Departments.Returns(_departmentRepository);
        _unitOfWork.Employees.Returns(_employeeRepository);
    }

    [Fact]
    public async Task CreateEmployee_WhenValidAndUnique_PersistsAndReturnsEmployeeDto()
    {
        Department department = Department.Create("TI", "Tecnología").Value;
        _departmentRepository.GetByIdAsync(department.Id, Arg.Any<CancellationToken>())
            .Returns(department);
        _employeeRepository.ExistsByDominicanIdAsync("00112345673", null, Arg.Any<CancellationToken>())
            .Returns(false);
        _employeeRepository.ExistsByEmailAsync("juan@empresa.com.do", null, Arg.Any<CancellationToken>())
            .Returns(false);

        var handler = new CreateEmployeeCommandHandler(_unitOfWork);
        var command = new CreateEmployeeCommand(
            "Juan",
            "Pérez",
            "001-1234567-3",
            "juan@empresa.com.do",
            "809-555-1000",
            "Ingeniero de Software",
            department.Id,
            85_000m,
            ContractType.Indefinite,
            DominicanProvince.DistritoNacional,
            new DateOnly(2024, 6, 1));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("001-1234567-3", result.Value.DominicanId);
        Assert.Equal("TI", result.Value.DepartmentCode);
        await _employeeRepository.Received(1).AddAsync(Arg.Any<Employee>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateEmployee_WhenDuplicateCedula_ReturnsConflictError()
    {
        Department department = Department.Create("TI", "Tecnología").Value;
        _departmentRepository.GetByIdAsync(department.Id, Arg.Any<CancellationToken>())
            .Returns(department);
        _employeeRepository.ExistsByDominicanIdAsync("00112345673", null, Arg.Any<CancellationToken>())
            .Returns(true);

        var handler = new CreateEmployeeCommandHandler(_unitOfWork);
        var command = new CreateEmployeeCommand(
            "Juan",
            "Pérez",
            "001-1234567-3",
            "juan@empresa.com.do",
            "809-555-1000",
            "Ingeniero de Software",
            department.Id,
            85_000m,
            ContractType.Indefinite,
            DominicanProvince.DistritoNacional,
            new DateOnly(2024, 6, 1));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal("Employee.DuplicateDominicanId", result.Error.Code);
    }

    [Fact]
    public async Task GetEmployeePayroll_WhenEmployeeExists_ReturnsPayrollSummary()
    {
        Department department = Department.Create("FIN", "Finanzas").Value;
        Employee employee = Employee.Create(
            "Ana",
            "Martínez",
            "001-0987654-0",
            "ana@empresa.com.do",
            "809-555-2020",
            "Analista",
            department.Id,
            45_000m,
            ContractType.Indefinite,
            DominicanProvince.DistritoNacional,
            new DateOnly(2024, 1, 10)).Value;

        _employeeRepository.GetByIdWithDepartmentAsync(employee.Id, Arg.Any<CancellationToken>())
            .Returns(employee);

        var handler = new GetEmployeePayrollQueryHandler(_unitOfWork);
        var result = await handler.Handle(new GetEmployeePayrollQuery(employee.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("001-0987654-0", result.Value.DominicanId);
        Assert.Equal(41_192.17m, result.Value.Payroll.MonthlyNetSalary);
    }
}
