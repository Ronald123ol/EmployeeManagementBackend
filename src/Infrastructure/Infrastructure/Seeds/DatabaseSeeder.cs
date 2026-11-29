using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Infrastructure.Seeds;

public static class DatabaseSeeder
{
    public static async Task InitialiseAsync(ApplicationDbContext context, ILogger logger)
    {
        const int maxAttempts = 6;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await context.Database.MigrateAsync();

                if (await context.Departments.AnyAsync())
                {
                    return;
                }

                await SeedSampleDataAsync(context, logger);
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                logger.LogWarning(
                    ex,
                    "Intento {Attempt}/{MaxAttempts}: esperando disponibilidad de SQL Server para aplicar migraciones...",
                    attempt,
                    maxAttempts);

                await Task.Delay(TimeSpan.FromSeconds(3));
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "No fue posible aplicar migraciones o insertar datos semilla automáticamente al iniciar. Verifique que SQL Server esté disponible.");
            }
        }
    }

    private static async Task SeedSampleDataAsync(ApplicationDbContext context, ILogger logger)
    {
        Department itDept = Department.Create("TI", "Tecnología de la Información", "Desarrollo de software, infraestructura y ciberseguridad").Value;
            Department hrDept = Department.Create("RRHH", "Gestión Humana", "Reclutamiento, nómina TSS y bienestar laboral").Value;
            Department finDept = Department.Create("FIN", "Finanzas y Contabilidad", "Contabilidad general, reportes DGII y presupuesto").Value;
            Department opsDept = Department.Create("OPS", "Operaciones y Logística", "Cadena de suministro y operaciones nacionales").Value;
            Department salesDept = Department.Create("VENT", "Comercial y Ventas", "Gestión comercial corporativa y atención al cliente").Value;

            Department[] departments = [itDept, hrDept, finDept, opsDept, salesDept];
            await context.Departments.AddRangeAsync(departments);

            Employee[] employees =
            [
                Employee.Create(
                    "Juan Carlos",
                    "Pérez Méndez",
                    "001-1234567-3",
                    "juan.perez@empresa.com.do",
                    "809-555-1001",
                    "Arquitecto de Software Senior",
                    itDept.Id,
                    145_000m,
                    ContractType.Indefinite,
                    DominicanProvince.DistritoNacional,
                    new DateOnly(2022, 3, 15)).Value,

                Employee.Create(
                    "María Fernanda",
                    "Rodríguez Santos",
                    "402-2045678-0",
                    "maria.rodriguez@empresa.com.do",
                    "829-555-1002",
                    "Desarrolladora Backend .NET",
                    itDept.Id,
                    85_000m,
                    ContractType.Indefinite,
                    DominicanProvince.SantoDomingo,
                    new DateOnly(2023, 7, 1)).Value,

                Employee.Create(
                    "Luis Alberto",
                    "Gómez Tavárez",
                    "031-0456789-0",
                    "luis.gomez@empresa.com.do",
                    "809-555-1003",
                    "Coordinador de Operaciones Cibao",
                    opsDept.Id,
                    65_000m,
                    ContractType.Indefinite,
                    DominicanProvince.Santiago,
                    new DateOnly(2021, 11, 10)).Value,

                Employee.Create(
                    "Ana Lucía",
                    "Martínez Polanco",
                    "001-0987654-0",
                    "ana.martinez@empresa.com.do",
                    "849-555-1004",
                    "Especialista de Nómina y TSS",
                    hrDept.Id,
                    48_000m,
                    ContractType.Indefinite,
                    DominicanProvince.DistritoNacional,
                    new DateOnly(2023, 2, 20)).Value,

                Employee.Create(
                    "Pedro José",
                    "Hernández Concepción",
                    "047-0112233-7",
                    "pedro.hernandez@empresa.com.do",
                    "809-555-1005",
                    "Analista Contable Junior",
                    finDept.Id,
                    35_000m,
                    ContractType.FixedTerm,
                    DominicanProvince.LaVega,
                    new DateOnly(2024, 5, 6)).Value,

                Employee.Create(
                    "Yohanna",
                    "Almonte Castillo",
                    "028-0054321-3",
                    "yohanna.almonte@empresa.com.do",
                    "829-555-1006",
                    "Ejecutiva de Cuentas Zona Este",
                    salesDept.Id,
                    55_000m,
                    ContractType.Indefinite,
                    DominicanProvince.LaAltagracia,
                    new DateOnly(2023, 9, 12)).Value,

                Employee.Create(
                    "Carlos Manuel",
                    "Vásquez Ureña",
                    "037-0067890-1",
                    "carlos.vasquez@empresa.com.do",
                    "809-555-1007",
                    "Pasante de Soporte Técnico",
                    itDept.Id,
                    28_000m,
                    ContractType.Internship,
                    DominicanProvince.PuertoPlata,
                    new DateOnly(2025, 1, 15)).Value,

                Employee.Create(
                    "Gabriela",
                    "Báez Despradel",
                    "223-0123456-7",
                    "gabriela.baez@empresa.com.do",
                    "809-555-1008",
                    "Directora Financiera",
                    finDept.Id,
                    210_000m,
                    ContractType.Indefinite,
                    DominicanProvince.SantoDomingo,
                    new DateOnly(2020, 6, 1)).Value
            ];

            await context.Employees.AddRangeAsync(employees);
            await context.SaveChangesAsync();

        logger.LogInformation(
            "Base de datos inicializada exitosamente con {DepartmentCount} departamentos y {EmployeeCount} empleados de ejemplo.",
            departments.Length,
            employees.Length);
    }
}
