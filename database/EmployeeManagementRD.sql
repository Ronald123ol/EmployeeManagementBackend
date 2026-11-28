/* =========================================================================================
   EmployeeManagement RD — Script de Base de Datos (SQL Server / T-SQL)
   Motor: Microsoft SQL Server (2019+ / LocalDB / Express / Developer)
   Descripción:
     1. Crea la base de datos [EmployeeManagementRD] si no existe.
     2. Crea las tablas [Departments], [Employees] e historial [__EFMigrationsHistory]
        (100% compatible con las migraciones automáticas de Entity Framework Core 10).
     3. Configura claves primarias, claves foráneas (Restrict) e índices únicos filtrados
        para soportar borrado lógico (Soft Delete: [IsDeleted] = 0).
     4. Inserta los datos iniciales de prueba (5 departamentos y 8 empleados dominicanos).
   ========================================================================================= */

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Crear Base de Datos si no existe
IF DB_ID(N'EmployeeManagementRD') IS NULL
BEGIN
    CREATE DATABASE [EmployeeManagementRD];
END;
GO

USE [EmployeeManagementRD];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 2. Tabla de Historial de Migraciones de EF Core (evita conflictos al iniciar la API)
IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId]    NVARCHAR(150) NOT NULL,
        [ProductVersion] NVARCHAR(32)  NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

-- 3. Tabla: Departments (Departamentos Organizacionales)
IF OBJECT_ID(N'[dbo].[Departments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Departments] (
        [Id]           UNIQUEIDENTIFIER NOT NULL,
        [Code]         NVARCHAR(15)     NOT NULL,
        [Name]         NVARCHAR(100)    NOT NULL,
        [Description]  NVARCHAR(300)    NULL,
        [IsActive]     BIT              NOT NULL,
        [CreatedAtUtc] DATETIME2        NOT NULL,
        [UpdatedAtUtc] DATETIME2        NULL,
        [IsDeleted]    BIT              NOT NULL,
        [DeletedAtUtc] DATETIME2        NULL,
        CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])
    );
END;
GO

-- 4. Tabla: Employees (Colaboradores de República Dominicana)
IF OBJECT_ID(N'[dbo].[Employees]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Employees] (
        [Id]                 UNIQUEIDENTIFIER NOT NULL,
        [FirstName]          NVARCHAR(80)     NOT NULL,
        [LastName]           NVARCHAR(80)     NOT NULL,
        [DominicanId]        CHAR(11)         NOT NULL, -- Cédula RD sin guiones (11 dígitos JCE)
        [Email]              NVARCHAR(150)    NOT NULL,
        [PhoneNumber]        NVARCHAR(25)     NOT NULL,
        [Position]           NVARCHAR(100)    NOT NULL,
        [DepartmentId]       UNIQUEIDENTIFIER NOT NULL,
        [MonthlyGrossSalary] DECIMAL(18, 2)   NOT NULL, -- Salario Bruto Mensual en DOP (RD$)
        [ContractType]       NVARCHAR(30)     NOT NULL, -- Indefinite | FixedTerm | Temporary | Internship
        [Province]           NVARCHAR(40)     NOT NULL, -- 32 demarcaciones de República Dominicana
        [HireDate]           DATE             NOT NULL,
        [Status]             NVARCHAR(30)     NOT NULL, -- Active | Vacation | OnLeave | Terminated
        [CreatedAtUtc]       DATETIME2        NOT NULL,
        [UpdatedAtUtc]       DATETIME2        NULL,
        [IsDeleted]          BIT              NOT NULL,
        [DeletedAtUtc]       DATETIME2        NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Employees_Departments_DepartmentId]
            FOREIGN KEY ([DepartmentId])
            REFERENCES [dbo].[Departments] ([Id])
            ON DELETE NO ACTION
    );
END;
GO

-- 5. Índices y Restricciones Únicas Filtradas (Soft Delete)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Departments_Code' AND object_id = OBJECT_ID(N'[dbo].[Departments]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Departments_Code]
        ON [dbo].[Departments] ([Code])
        WHERE ([IsDeleted] = 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Employees_DepartmentId' AND object_id = OBJECT_ID(N'[dbo].[Employees]'))
BEGIN
    CREATE INDEX [IX_Employees_DepartmentId]
        ON [dbo].[Employees] ([DepartmentId]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Employees_DominicanId' AND object_id = OBJECT_ID(N'[dbo].[Employees]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Employees_DominicanId]
        ON [dbo].[Employees] ([DominicanId])
        WHERE ([IsDeleted] = 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Employees_Email' AND object_id = OBJECT_ID(N'[dbo].[Employees]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Employees_Email]
        ON [dbo].[Employees] ([Email])
        WHERE ([IsDeleted] = 0);
END;
GO

-- Registrar la migración inicial para compatibilidad directa con EF Core
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261126051854_InitialCreate')
BEGIN
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126051854_InitialCreate', N'10.0.5');
END;
GO

-- 6. Datos Semilla (5 Departamentos y 8 Empleados Dominicanos)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Departments])
BEGIN
    DECLARE @NowUtc DATETIME2 = SYSUTCDATETIME();

    DECLARE @DeptTI   UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111101';
    DECLARE @DeptRRHH UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111102';
    DECLARE @DeptFIN  UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111103';
    DECLARE @DeptOPS  UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111104';
    DECLARE @DeptVENT UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111105';

    INSERT INTO [dbo].[Departments]
        ([Id], [Code], [Name], [Description], [IsActive], [CreatedAtUtc], [UpdatedAtUtc], [IsDeleted], [DeletedAtUtc])
    VALUES
        (@DeptTI,   N'TI',   N'Tecnología de la Información', N'Desarrollo de software, infraestructura y ciberseguridad', 1, @NowUtc, NULL, 0, NULL),
        (@DeptRRHH, N'RRHH', N'Gestión Humana',               N'Reclutamiento, nómina TSS y bienestar laboral',            1, @NowUtc, NULL, 0, NULL),
        (@DeptFIN,  N'FIN',  N'Finanzas y Contabilidad',      N'Contabilidad general, reportes DGII y presupuesto',        1, @NowUtc, NULL, 0, NULL),
        (@DeptOPS,  N'OPS',  N'Operaciones y Logística',      N'Cadena de suministro y operaciones nacionales',            1, @NowUtc, NULL, 0, NULL),
        (@DeptVENT, N'VENT', N'Comercial y Ventas',           N'Gestión comercial corporativa y atención al cliente',      1, @NowUtc, NULL, 0, NULL);

    INSERT INTO [dbo].[Employees]
        ([Id], [FirstName], [LastName], [DominicanId], [Email], [PhoneNumber], [Position], [DepartmentId], [MonthlyGrossSalary], [ContractType], [Province], [HireDate], [Status], [CreatedAtUtc], [UpdatedAtUtc], [IsDeleted], [DeletedAtUtc])
    VALUES
        (NEWID(), N'Juan Carlos',    N'Pérez Méndez',         '00112345673', N'juan.perez@empresa.com.do',      N'809-555-1001', N'Arquitecto de Software Senior',    @DeptTI,   145000.00, N'Indefinite', N'DistritoNacional', '2022-03-15', N'Active', @NowUtc, NULL, 0, NULL),
        (NEWID(), N'María Fernanda', N'Rodríguez Santos',     '40220456780', N'maria.rodriguez@empresa.com.do', N'829-555-1002', N'Desarrolladora Backend .NET',      @DeptTI,    85000.00, N'Indefinite', N'SantoDomingo',     '2023-07-01', N'Active', @NowUtc, NULL, 0, NULL),
        (NEWID(), N'Luis Alberto',   N'Gómez Tavárez',        '03104567890', N'luis.gomez@empresa.com.do',      N'809-555-1003', N'Coordinador de Operaciones Cibao', @DeptOPS,   65000.00, N'Indefinite', N'Santiago',         '2021-11-10', N'Active', @NowUtc, NULL, 0, NULL),
        (NEWID(), N'Ana Lucía',      N'Martínez Polanco',     '00109876540', N'ana.martinez@empresa.com.do',    N'849-555-1004', N'Especialista de Nómina y TSS',     @DeptRRHH,  48000.00, N'Indefinite', N'DistritoNacional', '2023-02-20', N'Active', @NowUtc, NULL, 0, NULL),
        (NEWID(), N'Pedro José',     N'Hernández Concepción', '04701122337', N'pedro.hernandez@empresa.com.do', N'809-555-1005', N'Analista Contable Junior',         @DeptFIN,   35000.00, N'FixedTerm',  N'LaVega',           '2024-05-06', N'Active', @NowUtc, NULL, 0, NULL),
        (NEWID(), N'Yohanna',        N'Almonte Castillo',     '02800543213', N'yohanna.almonte@empresa.com.do', N'829-555-1006', N'Ejecutiva de Cuentas Zona Este',   @DeptVENT,  55000.00, N'Indefinite', N'LaAltagracia',     '2023-09-12', N'Active', @NowUtc, NULL, 0, NULL),
        (NEWID(), N'Carlos Manuel',  N'Vásquez Ureña',        '03700678901', N'carlos.vasquez@empresa.com.do',  N'809-555-1007', N'Pasante de Soporte Técnico',       @DeptTI,    28000.00, N'Internship', N'PuertoPlata',      '2025-01-15', N'Active', @NowUtc, NULL, 0, NULL),
        (NEWID(), N'Gabriela',       N'Báez Despradel',       '22301234567', N'gabriela.baez@empresa.com.do',   N'809-555-1008', N'Directora Financiera',             @DeptFIN,  210000.00, N'Indefinite', N'SantoDomingo',     '2020-06-01', N'Active', @NowUtc, NULL, 0, NULL);
END;
GO
