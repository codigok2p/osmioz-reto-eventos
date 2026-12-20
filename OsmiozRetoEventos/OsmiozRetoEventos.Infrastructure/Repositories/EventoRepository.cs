using Microsoft.EntityFrameworkCore;
using OsmiozRetoEventos.Application.DTOs.Common;
using OsmiozRetoEventos.Application.DTOs.Eventos;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Domain.Constants;
using OsmiozRetoEventos.Domain.Entities;
using OsmiozRetoEventos.Infrastructure.Persistence;

namespace OsmiozRetoEventos.Infrastructure.Repositories;

public class EventoRepository : IEventoRepository
{
    private readonly RetoEventosDbContext _dbContext;

    public EventoRepository(RetoEventosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResultDto<EventoDto>> ListarPaginadoAsync(EventoFilterDto filtro, CancellationToken ct = default)
    {
        var query = _dbContext.Eventos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.Nombre))
        {
            var termino = filtro.Nombre.Trim();
            query = query.Where(e => e.Nombre.Contains(termino));
        }

        if (filtro.FechaDesde.HasValue)
        {
            var desde = filtro.FechaDesde.Value;
            query = query.Where(e => e.FechaEvento >= desde);
        }

        if (filtro.FechaHasta.HasValue)
        {
            var hasta = filtro.FechaHasta.Value;
            if (hasta.TimeOfDay == TimeSpan.Zero)
            {
                var finDiaExclusivo = hasta.Date.AddDays(1);
                query = query.Where(e => e.FechaEvento < finDiaExclusivo);
            }
            else
            {
                query = query.Where(e => e.FechaEvento <= hasta);
            }
        }

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
        {
            query = query.Where(e => e.Estado == filtro.Estado);
        }

        var totalCount = await query.CountAsync(ct);

        var rows = await query
            .OrderBy(e => e.FechaEvento)
            .ThenBy(e => e.Id)
            .Skip((filtro.Page - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .Select(e => new
            {
                e.Id,
                e.Nombre,
                e.FechaEvento,
                e.PrecioEntrada,
                e.CapacidadTotal,
                e.Estado,
                e.FechaCreacion,
                EntradasVendidas = e.Ventas
                    .Where(v => v.Estado == EstadoVenta.Confirmada)
                    .Sum(v => (int?)v.CantidadEntradas) ?? 0,
                EntradasAnuladas = e.Ventas
                    .Where(v => v.Estado == EstadoVenta.Anulada)
                    .Sum(v => (int?)v.CantidadEntradas) ?? 0
            })
            .ToListAsync(ct);

        var ahoraUtc = DateTime.UtcNow;

        var items = rows.Select(r =>
        {
            var disponibles = Math.Max(0, r.CapacidadTotal - r.EntradasVendidas);
            return new EventoDto
            {
                Id = r.Id,
                Nombre = r.Nombre,
                FechaEvento = r.FechaEvento,
                PrecioEntrada = r.PrecioEntrada,
                CapacidadTotal = r.CapacidadTotal,
                EntradasVendidas = r.EntradasVendidas,
                EntradasAnuladas = r.EntradasAnuladas,
                EntradasDisponibles = disponibles,
                Estado = r.Estado,
                FechaCreacion = r.FechaCreacion,
                DisponibleParaVenta = r.Estado == EstadoEvento.Activo &&
                                      r.FechaEvento > ahoraUtc &&
                                      disponibles > 0
            };
        }).ToList();

        return new PagedResultDto<EventoDto>
        {
            Items = items,
            Page = filtro.Page,
            PageSize = filtro.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<EventoDto?> ObtenerDetallePorIdAsync(int id, CancellationToken ct = default)
    {
        var row = await _dbContext.Eventos
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new
            {
                e.Id,
                e.Nombre,
                e.FechaEvento,
                e.PrecioEntrada,
                e.CapacidadTotal,
                e.Estado,
                e.FechaCreacion,
                EntradasVendidas = e.Ventas
                    .Where(v => v.Estado == EstadoVenta.Confirmada)
                    .Sum(v => (int?)v.CantidadEntradas) ?? 0,
                EntradasAnuladas = e.Ventas
                    .Where(v => v.Estado == EstadoVenta.Anulada)
                    .Sum(v => (int?)v.CantidadEntradas) ?? 0
            })
            .FirstOrDefaultAsync(ct);

        if (row is null)
        {
            return null;
        }

        var disponibles = Math.Max(0, row.CapacidadTotal - row.EntradasVendidas);
        return new EventoDto
        {
            Id = row.Id,
            Nombre = row.Nombre,
            FechaEvento = row.FechaEvento,
            PrecioEntrada = row.PrecioEntrada,
            CapacidadTotal = row.CapacidadTotal,
            EntradasVendidas = row.EntradasVendidas,
            EntradasAnuladas = row.EntradasAnuladas,
            EntradasDisponibles = disponibles,
            Estado = row.Estado,
            FechaCreacion = row.FechaCreacion,
            DisponibleParaVenta = row.Estado == EstadoEvento.Activo &&
                                  row.FechaEvento > DateTime.UtcNow &&
                                  disponibles > 0
        };
    }

    public async Task<Evento?> ObtenerEntidadPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _dbContext.Eventos.FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<int> ObtenerEntradasVendidasConfirmadasAsync(int eventoId, CancellationToken ct = default)
    {
        return await _dbContext.Ventas
            .AsNoTracking()
            .Where(v => v.EventoId == eventoId && v.Estado == EstadoVenta.Confirmada)
            .SumAsync(v => (int?)v.CantidadEntradas, ct) ?? 0;
    }

    public async Task<Evento> CrearAsync(Evento evento, CancellationToken ct = default)
    {
        await _dbContext.Eventos.AddAsync(evento, ct);
        await _dbContext.SaveChangesAsync(ct);
        return evento;
    }

    public async Task ActualizarAsync(Evento evento, CancellationToken ct = default)
    {
        _dbContext.Eventos.Update(evento);
        await _dbContext.SaveChangesAsync(ct);
    }
}
