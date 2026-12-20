-- =============================================
-- 03_seed_data.sql
-- Datos iniciales de prueba (idempotente)
-- Contraseñas reales hasheadas con BCrypt (workFactor = 11):
--   admin@eventos.com     -> Admin123!
--   vendedor1@eventos.com -> Vendedor123!
--   vendedor2@eventos.com -> Vendedor123!
-- =============================================

USE RetoEventosDb;
GO

-- =============================================
-- Usuarios de prueba (1 Admin y 2 Vendedores)
-- El segundo vendedor facilita probar que cada vendedor
-- solo visualiza sus propias ventas.
-- =============================================
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Email = N'admin@eventos.com')
BEGIN
    INSERT INTO dbo.Usuarios (NombreCompleto, Email, PasswordHash, Rol, Activo)
    VALUES (
        N'Administrador General',
        N'admin@eventos.com',
        N'$2a$11$BRDjps6pFzddBBe4khFbx.OqdMoV7u6O7obygPZ69fF/sL8X07i4C',
        N'Admin',
        1
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Email = N'vendedor1@eventos.com')
BEGIN
    INSERT INTO dbo.Usuarios (NombreCompleto, Email, PasswordHash, Rol, Activo)
    VALUES (
        N'Carlos Vendedor',
        N'vendedor1@eventos.com',
        N'$2a$11$oHwdgMHArUgufcI7sQSiruz7sqV1Og0apMk7/qkC8uBlbYTrNAxoi',
        N'Vendedor',
        1
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Email = N'vendedor2@eventos.com')
BEGIN
    INSERT INTO dbo.Usuarios (NombreCompleto, Email, PasswordHash, Rol, Activo)
    VALUES (
        N'Lucía Vendedora',
        N'vendedor2@eventos.com',
        N'$2a$11$7l9m0eEi.SanTR0JQJ6iruscMP2w.3SyjKJb17mi6SKkPeaLVfWjS',
        N'Vendedor',
        1
    );
END
GO

-- =============================================
-- Eventos de prueba requeridos por el enunciado:
-- 1) Activo con cupo de 5 y fecha futura
-- 2) Inactivo con fecha futura
-- 3) Con fecha ya pasada
-- (Extra) 4) Activo con mayor cupo para pruebas generales
-- =============================================
IF NOT EXISTS (SELECT 1 FROM dbo.Eventos WHERE Nombre = N'Concierto Rock Sinfónico (Cupo Limitado)')
BEGIN
    INSERT INTO dbo.Eventos (Nombre, FechaEvento, PrecioEntrada, CapacidadTotal, Estado)
    VALUES (
        N'Concierto Rock Sinfónico (Cupo Limitado)',
        DATEADD(DAY, 30, SYSUTCDATETIME()),
        120.00,
        5,
        N'Activo'
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Eventos WHERE Nombre = N'Festival Electrónico (Suspendido)')
BEGIN
    INSERT INTO dbo.Eventos (Nombre, FechaEvento, PrecioEntrada, CapacidadTotal, Estado)
    VALUES (
        N'Festival Electrónico (Suspendido)',
        DATEADD(DAY, 45, SYSUTCDATETIME()),
        95.50,
        100,
        N'Inactivo'
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Eventos WHERE Nombre = N'Feria Gastronómica (Evento Pasado)')
BEGIN
    INSERT INTO dbo.Eventos (Nombre, FechaEvento, PrecioEntrada, CapacidadTotal, Estado)
    VALUES (
        N'Feria Gastronómica (Evento Pasado)',
        DATEADD(DAY, -15, SYSUTCDATETIME()),
        50.00,
        80,
        N'Activo'
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Eventos WHERE Nombre = N'Stand-Up Comedy Night')
BEGIN
    INSERT INTO dbo.Eventos (Nombre, FechaEvento, PrecioEntrada, CapacidadTotal, Estado)
    VALUES (
        N'Stand-Up Comedy Night',
        DATEADD(DAY, 60, SYSUTCDATETIME()),
        65.00,
        50,
        N'Activo'
    );
END
GO
