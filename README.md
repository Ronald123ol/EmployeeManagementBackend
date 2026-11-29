# EmployeeManagement RD — Backend API 🇩🇴

Este proyecto es el **backend (servidor y motor lógico)** de un sistema de **Gestión de Empleados y Nómina adaptado a la República Dominicana**. Se encarga de recibir las solicitudes de la aplicación web, validar que los datos sean correctos, aplicar las leyes laborales dominicanas y guardar la información de forma segura en una base de datos.

---

## ¿Qué hace exactamente?

1. **Organiza empleados y departamentos:** Permite registrar, buscar, filtrar y actualizar el personal de una empresa junto con su departamento, cargo, tipo de contrato, provincia y estado laboral (*Activo, En Vacaciones, En Licencia o Desvinculado*).
2. **Valida documentos reales del país:** Comprueba automáticamente que la **Cédula Dominicana** de 11 dígitos sea auténtica (usando la fórmula oficial de validación de la JCE) y que los teléfonos tengan formato local (`809`, `829`, `849`).
3. **Calcula la nómina y los descuentos de ley:** A partir del salario bruto mensual en pesos (`RD$`), calcula al instante:
   - **TSS (Seguridad Social):** Aporte de pensión (**AFP 2.87%**) y seguro médico (**SFS 3.04%**), respetando los topes salariales vigentes.
   - **ISR (Impuesto Sobre la Renta — DGII):** Calcula si el salario está exento o cuánto debe pagar según los tramos anuales (`15%`, `20%` o `25%`).
   - **Salario Neto y Doble Sueldo:** Determina el monto final que recibe el empleado y la provisión mensual de **Regalía Pascual** (`1/12`).
4. **Entrega métricas para reportes:** Resume cuántos empleados activos hay y cuánto gasta la empresa por departamento y por provincia, conservando el historial mediante borrado seguro (*soft delete*).

---

## ¿Con qué está construido?

- **.NET 10 (C#) & ASP.NET Core Web API** para exponer servicios RESTful rápidos y documentados con **Swagger UI**.
- **Clean Architecture + CQRS (MediatR)** para mantener las reglas de negocio ordenadas y separadas de la base de datos.
- **Entity Framework Core + SQL Server** para guardar y consultar la información.
- **FluentValidation & xUnit** para validar datos de entrada y verificar los cálculos con pruebas automáticas.

### Estructura general

```text
EmployeeManagement.sln
├── database/
│   └── EmployeeManagementRD.sql  # Script SQL Server listo para ejecutar (tablas + datos semilla)
├── src/
│   ├── Core/Domain/              # Entidades, validación de Cédula y calculadora TSS / ISR
│   ├── Core/Application/         # Casos de uso (crear, buscar, simular nómina, estadísticas)
│   ├── Infrastructure/           # Conexión a SQL Server, migraciones y datos de ejemplo
│   └── Presentation/Api/         # Endpoints HTTP (/api/employees, /api/departments, /api/payroll)
└── tests/UnitTests/              # Pruebas unitarias del sistema
```

---

## Cómo ejecutarlo con Docker (Todo incluido: BD + Backend + Frontend) 🐳

Si tienes **Docker Desktop** abierto, puedes levantar la Base de Datos SQL Server, el Backend y la aplicación web Angular al mismo tiempo con un solo comando:

```powershell
docker compose up -d
```

- **Aplicación Web:** `http://localhost:4200`
- **Swagger UI (API):** `http://localhost:5227/swagger`
- **SQL Server (opcional):** `localhost,14333` (`sa` / `Empl0yeeMgmt_RD2026!`)

---

## Cómo probar solo el Backend localmente (sin Docker)

1. **Iniciar el servidor:**
   ```powershell
   dotnet run --project src/Presentation/Api
   ```
   > Al arrancar en modo desarrollo, crea automáticamente la base de datos local en SQL Server (`EmployeeManagementRD`) y carga **5 departamentos y 8 empleados dominicanos de prueba**.

2. **Explorar la API en el navegador:**
   - Abre `http://localhost:5227/swagger` para ver y probar todas las funciones desde una interfaz interactiva.

3. **Ejecutar las pruebas automáticas (opcional):**
   ```powershell
   dotnet test EmployeeManagement.sln
   ```
