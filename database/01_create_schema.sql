-- =============================================
-- 01_create_schema.sql
-- Creación de base de datos, tablas, restricciones e índices
-- =============================================

IF DB_ID(N'RetoEventosDb') IS NULL
BEGIN
    CREATE DATABASE RetoEventosDb;
END
GO

USE RetoEventosDb;
GO

-- =============================================
-- Tabla: Usuarios
-- =============================================
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuarios PRIMARY KEY,
        NombreCompleto  NVARCHAR(120)     NOT NULL,
        Email           NVARCHAR(150)     NOT NULL CONSTRAINT UQ_Usuarios_Email UNIQUE,
        PasswordHash    NVARCHAR(255)     NOT NULL,
        Rol             NVARCHAR(20)      NOT NULL CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN (N'Admin', N'Vendedor')),
        Activo          BIT               NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT (1),
        FechaCreacion   DATETIME2(0)      NOT NULL CONSTRAINT DF_Usuarios_FechaCreacion DEFAULT (SYSUTCDATETIME())
    );
END
GO

-- =============================================
-- Tabla: Eventos
-- =============================================
IF OBJECT_ID(N'dbo.Eventos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Eventos (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Eventos PRIMARY KEY,
        Nombre          NVARCHAR(150)     NOT NULL,
        FechaEvento     DATETIME2(0)      NOT NULL,
        PrecioEntrada   DECIMAL(10,2)     NOT NULL CONSTRAINT CK_Eventos_Precio CHECK (PrecioEntrada >= 0),
        CapacidadTotal  INT               NOT NULL CONSTRAINT CK_Eventos_Capacidad CHECK (CapacidadTotal > 0),
        Estado          NVARCHAR(20)      NOT NULL CONSTRAINT DF_Eventos_Estado DEFAULT (N'Activo')
                                                   CONSTRAINT CK_Eventos_Estado CHECK (Estado IN (N'Activo', N'Inactivo')),
        FechaCreacion   DATETIME2(0)      NOT NULL CONSTRAINT DF_Eventos_FechaCreacion DEFAULT (SYSUTCDATETIME())
    );

    CREATE INDEX IX_Eventos_Estado_FechaEvento
        ON dbo.Eventos (Estado, FechaEvento)
        INCLUDE (Nombre, PrecioEntrada, CapacidadTotal);
END
GO

-- =============================================
-- Tabla: Ventas
-- =============================================
IF OBJECT_ID(N'dbo.Ventas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ventas (
        Id                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Ventas PRIMARY KEY,
        EventoId          INT               NOT NULL CONSTRAINT FK_Ventas_Eventos REFERENCES dbo.Eventos(Id),
        VendedorId        INT               NOT NULL CONSTRAINT FK_Ventas_Vendedor REFERENCES dbo.Usuarios(Id),
        CantidadEntradas  INT               NOT NULL CONSTRAINT CK_Ventas_Cantidad CHECK (CantidadEntradas > 0),
        PrecioUnitario    DECIMAL(10,2)     NOT NULL CONSTRAINT CK_Ventas_PrecioUnitario CHECK (PrecioUnitario >= 0),
        ImporteTotal      DECIMAL(12,2)     NOT NULL CONSTRAINT CK_Ventas_ImporteTotal CHECK (ImporteTotal >= 0),
        Estado            NVARCHAR(20)      NOT NULL CONSTRAINT DF_Ventas_Estado DEFAULT (N'Confirmada')
                                                     CONSTRAINT CK_Ventas_Estado CHECK (Estado IN (N'Confirmada', N'Anulada')),
        FechaVenta        DATETIME2(0)      NOT NULL CONSTRAINT DF_Ventas_FechaVenta DEFAULT (SYSUTCDATETIME()),
        FechaAnulacion    DATETIME2(0)      NULL,
        AnuladoPorId      INT               NULL CONSTRAINT FK_Ventas_AnuladoPor REFERENCES dbo.Usuarios(Id)
    );

    -- Índice clave para calcular rápidamente el cupo vendido confirmado
    CREATE INDEX IX_Ventas_EventoId_Estado
        ON dbo.Ventas (EventoId, Estado)
        INCLUDE (CantidadEntradas);

    -- Índice para consultar las ventas de un vendedor específico
    CREATE INDEX IX_Ventas_VendedorId_FechaVenta
        ON dbo.Ventas (VendedorId, FechaVenta DESC);
END
GO
