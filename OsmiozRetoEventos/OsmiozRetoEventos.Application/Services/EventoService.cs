using Microsoft.Extensions.Logging;
using OsmiozRetoEventos.Application.DTOs.Common;
using OsmiozRetoEventos.Application.DTOs.Eventos;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Application.Interfaces.Services;
using OsmiozRetoEventos.Domain.Constants;
using OsmiozRetoEventos.Domain.Entities;
using OsmiozRetoEventos.Domain.Exceptions;

namespace OsmiozRetoEventos.Application.Services;

public class EventoService : IEventoService
{
    private readonly IEventoRepository _eventoRepository;
    private readonly ILogger<EventoService> _logger;

    public EventoService(IEventoRepository eventoRepository, ILogger<EventoService> logger)
    {
        _eventoRepository = eventoRepository;
        _logger = logger;
    }

    public async Task<PagedResultDto<EventoDto>> ListarAsync(EventoFilterDto filtro, CancellationToken ct = default)
    {
        if (filtro.FechaDesde.HasValue && filtro.FechaHasta.HasValue && filtro.FechaDesde > filtro.FechaHasta)
        {
            throw new BusinessRuleException("La fecha desde no puede ser posterior a la fecha hasta.");
        }

        if (!string.IsNullOrWhiteSpace(filtro.Estado) && !EstadoEvento.EsValido(filtro.Estado))
        {
            throw new BusinessRuleException("El estado debe ser 'Activo' o 'Inactivo'.");
        }

        filtro.Page = filtro.Page < 1 ? 1 : filtro.Page;
        filtro.PageSize = filtro.PageSize switch
        {
            < 1 => 10,
            > 100 => 100,
            _ => filtro.PageSize
        };

        return await _eventoRepository.ListarPaginadoAsync(filtro, ct);
    }

    public async Task<EventoDto> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var evento = await _eventoRepository.ObtenerDetallePorIdAsync(id, ct);
        if (evento is null)
        {
            throw new NotFoundException($"No se encontró el evento con Id {id}.");
        }

        return evento;
    }

    public async Task<EventoDto> CrearAsync(CrearEventoRequestDto request, CancellationToken ct = default)
    {
        if (!EstadoEvento.EsValido(request.Estado))
        {
            throw new BusinessRuleException("El estado del evento debe ser 'Activo' o 'Inactivo'.");
        }

        if (request.PrecioEntrada < 0)
        {
            throw new BusinessRuleException("El precio de entrada no puede ser negativo.");
        }

        if (request.CapacidadTotal <= 0)
        {
            throw new BusinessRuleException("La capacidad total debe ser mayor a cero.");
        }

        var entidad = new Evento
        {
            Nombre = request.Nombre.Trim(),
            FechaEvento = DateTime.SpecifyKind(request.FechaEvento, DateTimeKind.Utc),
            PrecioEntrada = request.PrecioEntrada,
            CapacidadTotal = request.CapacidadTotal,
            Estado = request.Estado,
            FechaCreacion = DateTime.UtcNow
        };

        var creado = await _eventoRepository.CrearAsync(entidad, ct);
        _logger.LogInformation("Evento {EventoId} ('{Nombre}') creado correctamente.", creado.Id, creado.Nombre);

        return await ObtenerPorIdAsync(creado.Id, ct);
    }

    public async Task<EventoDto> ActualizarAsync(int id, ActualizarEventoRequestDto request, CancellationToken ct = default)
    {
        if (!EstadoEvento.EsValido(request.Estado))
        {
            throw new BusinessRuleException("El estado del evento debe ser 'Activo' o 'Inactivo'.");
        }

        var entidad = await _eventoRepository.ObtenerEntidadPorIdAsync(id, ct);
        if (entidad is null)
        {
            throw new NotFoundException($"No se encontró el evento con Id {id}.");
        }

        var vendidasConfirmadas = await _eventoRepository.ObtenerEntradasVendidasConfirmadasAsync(id, ct);
        if (request.CapacidadTotal < vendidasConfirmadas)
        {
            throw new ConflictException(
                $"No se puede reducir la capacidad total a {request.CapacidadTotal} porque ya existen {vendidasConfirmadas} entradas confirmadas vendidas.");
        }

        entidad.Nombre = request.Nombre.Trim();
        entidad.FechaEvento = DateTime.SpecifyKind(request.FechaEvento, DateTimeKind.Utc);
        entidad.PrecioEntrada = request.PrecioEntrada;
        entidad.CapacidadTotal = request.CapacidadTotal;
        entidad.Estado = request.Estado;

        await _eventoRepository.ActualizarAsync(entidad, ct);
        _logger.LogInformation("Evento {EventoId} actualizado correctamente.", id);

        return await ObtenerPorIdAsync(id, ct);
    }

    public async Task<EventoDto> CambiarEstadoAsync(int id, string nuevoEstado, CancellationToken ct = default)
    {
        if (!EstadoEvento.EsValido(nuevoEstado))
        {
            throw new BusinessRuleException("El estado del evento debe ser 'Activo' o 'Inactivo'.");
        }

        var entidad = await _eventoRepository.ObtenerEntidadPorIdAsync(id, ct);
        if (entidad is null)
        {
            throw new NotFoundException($"No se encontró el evento con Id {id}.");
        }

        entidad.Estado = nuevoEstado;
        await _eventoRepository.ActualizarAsync(entidad, ct);
        _logger.LogInformation("Estado del evento {EventoId} actualizado a {Estado}.", id, nuevoEstado);

        return await ObtenerPorIdAsync(id, ct);
    }
}
