-- =============================================
-- 02_stored_procedures.sql
-- Procedimientos almacenados sin SQL dinámico
-- =============================================

USE RetoEventosDb;
GO

-- =============================================
-- SP: Registrar venta con control de cupo y concurrencia
-- Sin SQL dinámico. Calcula el importe en servidor.
-- Códigos de resultado:
--   201 = Venta registrada exitosamente
--   400 = Datos inválidos / evento inactivo / evento pasado
--   404 = Evento o vendedor no encontrado
--   409 = Cupo insuficiente
-- =============================================
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarVenta
    @EventoId          INT,
    @VendedorId        INT,
    @CantidadEntradas  INT,
    @VentaId           INT            OUTPUT,
    @ImporteTotal      DECIMAL(12,2)  OUTPUT,
    @CupoRestante      INT            OUTPUT,
    @CodigoResultado   INT            OUTPUT,
    @Mensaje           NVARCHAR(250)  OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @VentaId = NULL;
    SET @ImporteTotal = 0;
    SET @CupoRestante = 0;

    IF @CantidadEntradas IS NULL OR @CantidadEntradas <= 0
    BEGIN
        SET @CodigoResultado = 400;
        SET @Mensaje = N'La cantidad de entradas debe ser mayor a cero.';
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Usuarios
        WHERE Id = @VendedorId
          AND Activo = 1
          AND Rol = N'Vendedor'
    )
    BEGIN
        SET @CodigoResultado = 404;
        SET @Mensaje = N'El vendedor no existe o no está habilitado para vender.';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CapacidadTotal   INT;
        DECLARE @PrecioEntrada    DECIMAL(10,2);
        DECLARE @EstadoEvento     NVARCHAR(20);
        DECLARE @FechaEvento      DATETIME2(0);
        DECLARE @EntradasVendidas INT;

        -- Bloqueo pesimista sobre la fila del evento para evitar sobreventa concurrente
        SELECT
            @CapacidadTotal = CapacidadTotal,
            @PrecioEntrada  = PrecioEntrada,
            @EstadoEvento   = Estado,
            @FechaEvento    = FechaEvento
        FROM dbo.Eventos WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @EventoId;

        IF @CapacidadTotal IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            SET @CodigoResultado = 404;
            SET @Mensaje = N'El evento especificado no existe.';
            RETURN;
        END

        IF @EstadoEvento <> N'Activo'
        BEGIN
            ROLLBACK TRANSACTION;
            SET @CodigoResultado = 400;
            SET @Mensaje = N'No se pueden vender entradas para un evento inactivo.';
            RETURN;
        END

        IF @FechaEvento <= SYSUTCDATETIME()
        BEGIN
            ROLLBACK TRANSACTION;
            SET @CodigoResultado = 400;
            SET @Mensaje = N'No se pueden vender entradas para un evento cuya fecha ya pasó.';
            RETURN;
        END

        -- Solo cuentan las ventas Confirmadas; las Anuladas liberan el cupo automáticamente
        SELECT @EntradasVendidas = ISNULL(SUM(CantidadEntradas), 0)
        FROM dbo.Ventas
        WHERE EventoId = @EventoId
          AND Estado = N'Confirmada';

        SET @CupoRestante = @CapacidadTotal - @EntradasVendidas;

        IF @CantidadEntradas > @CupoRestante
        BEGIN
            ROLLBACK TRANSACTION;
            SET @CodigoResultado = 409;
            SET @Mensaje = CONCAT(
                N'Cupo insuficiente. Entradas disponibles: ',
                @CupoRestante,
                N'.'
            );
            RETURN;
        END

        -- El servidor calcula el importe total (ignora cualquier valor del cliente)
        SET @ImporteTotal = @PrecioEntrada * @CantidadEntradas;

        INSERT INTO dbo.Ventas (
            EventoId,
            VendedorId,
            CantidadEntradas,
            PrecioUnitario,
            ImporteTotal,
            Estado,
            FechaVenta
        )
        VALUES (
            @EventoId,
            @VendedorId,
            @CantidadEntradas,
            @PrecioEntrada,
            @ImporteTotal,
            N'Confirmada',
            SYSUTCDATETIME()
        );

        SET @VentaId = CAST(SCOPE_IDENTITY() AS INT);
        SET @CupoRestante = @CupoRestante - @CantidadEntradas;

        COMMIT TRANSACTION;

        SET @CodigoResultado = 201;
        SET @Mensaje = N'Venta registrada correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

-- =============================================
-- SP: Anular venta (una sola vez, borrado lógico)
-- Devuelve las entradas al cupo del evento.
-- Códigos de resultado:
--   200 = Venta anulada correctamente
--   403 = Usuario no autorizado para anular ventas
--   404 = Venta no encontrada
--   409 = La venta ya se encontraba anulada
-- =============================================
CREATE OR ALTER PROCEDURE dbo.sp_AnularVenta
    @VentaId          INT,
    @AdminId          INT,
    @CodigoResultado  INT            OUTPUT,
    @Mensaje          NVARCHAR(250)  OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Usuarios
        WHERE Id = @AdminId
          AND Activo = 1
          AND Rol = N'Admin'
    )
    BEGIN
        SET @CodigoResultado = 403;
        SET @Mensaje = N'El usuario no existe o no tiene permisos de administrador para anular ventas.';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @EstadoActual NVARCHAR(20);

        SELECT @EstadoActual = Estado
        FROM dbo.Ventas WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @VentaId;

        IF @EstadoActual IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            SET @CodigoResultado = 404;
            SET @Mensaje = N'La venta especificada no existe.';
            RETURN;
        END

        IF @EstadoActual = N'Anulada'
        BEGIN
            ROLLBACK TRANSACTION;
            SET @CodigoResultado = 409;
            SET @Mensaje = N'La venta ya fue anulada anteriormente.';
            RETURN;
        END

        UPDATE dbo.Ventas
        SET Estado         = N'Anulada',
            FechaAnulacion = SYSUTCDATETIME(),
            AnuladoPorId   = @AdminId
        WHERE Id = @VentaId;

        COMMIT TRANSACTION;

        SET @CodigoResultado = 200;
        SET @Mensaje = N'Venta anulada correctamente. Las entradas fueron devueltas al cupo.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO
