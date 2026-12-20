using OsmiozRetoEventos.Application.DTOs.Common;
using OsmiozRetoEventos.Application.DTOs.Eventos;
using OsmiozRetoEventos.Domain.Entities;

namespace OsmiozRetoEventos.Application.Interfaces.Repositories;

public interface IEventoRepository
{
    Task<PagedResultDto<EventoDto>> ListarPaginadoAsync(EventoFilterDto filtro, CancellationToken ct = default);
    Task<EventoDto?> ObtenerDetallePorIdAsync(int id, CancellationToken ct = default);
    Task<Evento?> ObtenerEntidadPorIdAsync(int id, CancellationToken ct = default);
    Task<int> ObtenerEntradasVendidasConfirmadasAsync(int eventoId, CancellationToken ct = default);
    Task<Evento> CrearAsync(Evento evento, CancellationToken ct = default);
    Task ActualizarAsync(Evento evento, CancellationToken ct = default);
}
