# Sistema de Gestión de Empleados — República Dominicana 🇩🇴

API RESTful académica desarrollada en **.NET 10** aplicando **Clean Architecture**, **CQRS (MediatR)**, **FluentValidation**, **Repository + Unit of Work**, **Entity Framework Core con SQL Server** y **Swagger UI**.

---

## Estructura de Proyectos y Carpetas (Clean Architecture)

```text
EmployeeManagement.sln
├── src/
│   ├── Core/
│   │   ├── Application/               # [C#] Proyecto Application
│   │   │   ├── Behaviors/             # ValidationBehavior (Pipeline MediatR)
│   │   │   ├── DTOs/                  # DTOs de Departments y Employees
│   │   │   ├── Exceptions/            # ValidationAppException
│   │   │   ├── Features/              # Casos de uso CQRS (Commands y Queries por carpeta)
│   │   │   ├── Interfaces/            # IRepository, IEmployeeRepository, IDepartmentRepository, IUnitOfWork
│   │   │   ├── Parameters/            # EmployeeFilterParameters
│   │   │   ├── Wrappers/              # PagedResult
│   │   │   └── DependencyInjection.cs
│   │   └── Domain/                    # [C#] Proyecto Domain
│   │       ├── Common/                # BaseEntity, AuditableEntity, Result, Error
│   │       ├── Entities/              # Employee, Department
│   │       ├── Enums/                 # DominicanProvince (32), ContractType, EmployeeStatus
│   │       ├── Services/              # DominicanPayrollCalculator, DominicanPayrollRates
│   │       └── ValueObjects/          # DominicanId (algoritmo módulo 10 JCE)
│   ├── Infrastructure/
│   │   └── Infrastructure/            # [C#] Proyecto Infrastructure
│   │       ├── Configurations/        # Fluent API (EmployeeConfiguration, DepartmentConfiguration)
│   │       ├── Contexts/              # ApplicationDbContext
│   │       ├── Interceptors/          # AuditableEntityInterceptor
│   │       ├── Migrations/            # Migraciones EF Core SQL Server
│   │       ├── Repositories/          # GenericRepository, EmployeeRepository, DepartmentRepository, UnitOfWork
│   │       ├── Seeds/                 # DatabaseSeeder (departamentos y empleados RD)
│   │       └── DependencyInjection.cs
│   └── Presentation/
│       └── Api/                       # [C#] Proyecto Api
│           ├── Contracts/             # Request records de entrada
│           ├── Controllers/           # DepartmentsController, EmployeesController, PayrollController
│           ├── Extensions/            # ResultExtensions (ProblemDetails)
│           ├── Middlewares/           # GlobalExceptionHandler
│           └── Program.cs
└── tests/
    └── UnitTests/                     # [C#] Proyecto UnitTests (xUnit + NSubstitute)
        ├── Application/
        └── Domain/
```

---

## Cómo Ejecutar el Proyecto

1. **Compilar la solución**:
   ```powershell
   dotnet build EmployeeManagement.sln
   ```

2. **Ejecutar las pruebas unitarias**:
   ```powershell
   dotnet test EmployeeManagement.sln
   ```

3. **Iniciar la API**:
   ```powershell
   dotnet run --project src/Presentation/Api
   ```
   > En entorno `Development`, la API aplica automáticamente las migraciones sobre `(localdb)\MSSQLLocalDB` (`EmployeeManagementRD`) e inserta **5 departamentos y 8 empleados dominicanos de ejemplo**.

4. **Abrir Swagger UI**:
   - Navega a `http://localhost:5227/swagger`.
