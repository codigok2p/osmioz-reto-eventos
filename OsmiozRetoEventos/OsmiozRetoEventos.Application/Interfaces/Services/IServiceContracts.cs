using OsmiozRetoEventos.Application.DTOs.Auth;
using OsmiozRetoEventos.Application.DTOs.Common;
using OsmiozRetoEventos.Application.DTOs.Eventos;
using OsmiozRetoEventos.Application.DTOs.Ventas;

namespace OsmiozRetoEventos.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default);
}

public interface IEventoService
{
    Task<PagedResultDto<EventoDto>> ListarAsync(EventoFilterDto filtro, CancellationToken ct = default);
    Task<EventoDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<EventoDto> CrearAsync(CrearEventoRequestDto request, CancellationToken ct = default);
    Task<EventoDto> ActualizarAsync(int id, ActualizarEventoRequestDto request, CancellationToken ct = default);
    Task<EventoDto> CambiarEstadoAsync(int id, string nuevoEstado, CancellationToken ct = default);
}

public interface IVentaService
{
    Task<RegistrarVentaResponseDto> RegistrarVentaAsync(int vendedorId, RegistrarVentaRequestDto request, CancellationToken ct = default);
    Task<AnularVentaResponseDto> AnularVentaAsync(int ventaId, int adminId, CancellationToken ct = default);
    Task<IReadOnlyList<VentaDto>> ListarVentasAsync(int usuarioId, string rol, CancellationToken ct = default);
    Task<VentaDto> ObtenerVentaPorIdAsync(int ventaId, int usuarioId, string rol, CancellationToken ct = default);
}
