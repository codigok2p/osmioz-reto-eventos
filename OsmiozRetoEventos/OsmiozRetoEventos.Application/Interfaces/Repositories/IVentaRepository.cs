using OsmiozRetoEventos.Application.DTOs.Ventas;

namespace OsmiozRetoEventos.Application.Interfaces.Repositories;

public interface IVentaRepository
{
    Task<StoredProcedureVentaResult> RegistrarVentaSpAsync(int eventoId, int vendedorId, int cantidadEntradas, CancellationToken ct = default);
    Task<StoredProcedureAnulacionResult> AnularVentaSpAsync(int ventaId, int adminId, CancellationToken ct = default);
    Task<IReadOnlyList<VentaDto>> ObtenerTodasAsync(CancellationToken ct = default);
    Task<IReadOnlyList<VentaDto>> ObtenerPorVendedorAsync(int vendedorId, CancellationToken ct = default);
    Task<VentaDto?> ObtenerPorIdAsync(int ventaId, CancellationToken ct = default);
}
