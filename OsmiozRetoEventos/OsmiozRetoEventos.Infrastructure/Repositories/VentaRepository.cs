using System.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using OsmiozRetoEventos.Application.DTOs.Ventas;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Infrastructure.Persistence;

namespace OsmiozRetoEventos.Infrastructure.Repositories;

public class VentaRepository : IVentaRepository
{
    private readonly RetoEventosDbContext _dbContext;
    private readonly ISqlConnectionFactory _connectionFactory;

    public VentaRepository(RetoEventosDbContext dbContext, ISqlConnectionFactory connectionFactory)
    {
        _dbContext = dbContext;
        _connectionFactory = connectionFactory;
    }

    public async Task<StoredProcedureVentaResult> RegistrarVentaSpAsync(
        int eventoId,
        int vendedorId,
        int cantidadEntradas,
        CancellationToken ct = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@EventoId", eventoId, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@VendedorId", vendedorId, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@CantidadEntradas", cantidadEntradas, DbType.Int32, ParameterDirection.Input);

        parameters.Add("@VentaId", dbType: DbType.Int32, direction: ParameterDirection.Output);
        parameters.Add("@ImporteTotal", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 12, scale: 2);
        parameters.Add("@CupoRestante", dbType: DbType.Int32, direction: ParameterDirection.Output);
        parameters.Add("@CodigoResultado", dbType: DbType.Int32, direction: ParameterDirection.Output);
        parameters.Add("@Mensaje", dbType: DbType.String, direction: ParameterDirection.Output, size: 250);

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var command = new CommandDefinition(
            commandText: "dbo.sp_RegistrarVenta",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct);

        await connection.ExecuteAsync(command);

        return new StoredProcedureVentaResult
        {
            VentaId = parameters.Get<int?>("@VentaId"),
            ImporteTotal = parameters.Get<decimal?>("@ImporteTotal") ?? 0m,
            CupoRestante = parameters.Get<int?>("@CupoRestante") ?? 0,
            CodigoResultado = parameters.Get<int>("@CodigoResultado"),
            Mensaje = parameters.Get<string?>("@Mensaje") ?? string.Empty
        };
    }

    public async Task<StoredProcedureAnulacionResult> AnularVentaSpAsync(
        int ventaId,
        int adminId,
        CancellationToken ct = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@VentaId", ventaId, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@AdminId", adminId, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@CodigoResultado", dbType: DbType.Int32, direction: ParameterDirection.Output);
        parameters.Add("@Mensaje", dbType: DbType.String, direction: ParameterDirection.Output, size: 250);

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var command = new CommandDefinition(
            commandText: "dbo.sp_AnularVenta",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct);

        await connection.ExecuteAsync(command);

        return new StoredProcedureAnulacionResult
        {
            CodigoResultado = parameters.Get<int>("@CodigoResultado"),
            Mensaje = parameters.Get<string?>("@Mensaje") ?? string.Empty
        };
    }

    public async Task<IReadOnlyList<VentaDto>> ObtenerTodasAsync(CancellationToken ct = default)
    {
        return await ProyectarVentas(_dbContext.Ventas.AsNoTracking())
            .OrderByDescending(v => v.FechaVenta)
            .ThenByDescending(v => v.Id)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<VentaDto>> ObtenerPorVendedorAsync(int vendedorId, CancellationToken ct = default)
    {
        return await ProyectarVentas(_dbContext.Ventas.AsNoTracking().Where(v => v.VendedorId == vendedorId))
            .OrderByDescending(v => v.FechaVenta)
            .ThenByDescending(v => v.Id)
            .ToListAsync(ct);
    }

    public async Task<VentaDto?> ObtenerPorIdAsync(int ventaId, CancellationToken ct = default)
    {
        return await ProyectarVentas(_dbContext.Ventas.AsNoTracking().Where(v => v.Id == ventaId))
            .FirstOrDefaultAsync(ct);
    }

    private static IQueryable<VentaDto> ProyectarVentas(IQueryable<Domain.Entities.Venta> query)
    {
        return query.Select(v => new VentaDto
        {
            Id = v.Id,
            EventoId = v.EventoId,
            EventoNombre = v.Evento != null ? v.Evento.Nombre : string.Empty,
            FechaEvento = v.Evento != null ? v.Evento.FechaEvento : DateTime.MinValue,
            VendedorId = v.VendedorId,
            VendedorNombre = v.Vendedor != null ? v.Vendedor.NombreCompleto : string.Empty,
            CantidadEntradas = v.CantidadEntradas,
            PrecioUnitario = v.PrecioUnitario,
            ImporteTotal = v.ImporteTotal,
            Estado = v.Estado,
            FechaVenta = v.FechaVenta,
            FechaAnulacion = v.FechaAnulacion,
            AnuladoPorId = v.AnuladoPorId,
            AnuladoPorNombre = v.AnuladoPor != null ? v.AnuladoPor.NombreCompleto : null
        });
    }
}
