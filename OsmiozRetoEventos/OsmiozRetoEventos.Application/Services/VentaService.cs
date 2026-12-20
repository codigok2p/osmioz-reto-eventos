using Microsoft.Extensions.Logging;
using OsmiozRetoEventos.Application.DTOs.Ventas;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Application.Interfaces.Services;
using OsmiozRetoEventos.Domain.Constants;
using OsmiozRetoEventos.Domain.Exceptions;

namespace OsmiozRetoEventos.Application.Services;

public class VentaService : IVentaService
{
    private readonly IVentaRepository _ventaRepository;
    private readonly ILogger<VentaService> _logger;

    public VentaService(IVentaRepository ventaRepository, ILogger<VentaService> logger)
    {
        _ventaRepository = ventaRepository;
        _logger = logger;
    }

    public async Task<RegistrarVentaResponseDto> RegistrarVentaAsync(
        int vendedorId,
        RegistrarVentaRequestDto request,
        CancellationToken ct = default)
    {
        if (request.EventoId <= 0)
        {
            throw new BusinessRuleException("Debe especificar un evento válido.");
        }

        if (request.CantidadEntradas <= 0)
        {
            throw new BusinessRuleException("La cantidad de entradas debe ser mayor a cero.");
        }

        var resultado = await _ventaRepository.RegistrarVentaSpAsync(
            request.EventoId,
            vendedorId,
            request.CantidadEntradas,
            ct);

        switch (resultado.CodigoResultado)
        {
            case 201 when resultado.VentaId.HasValue:
                _logger.LogInformation(
                    "Venta {VentaId} registrada para Evento {EventoId} por Vendedor {VendedorId}. Cantidad: {Cantidad}, Total: {Total}, CupoRestante: {CupoRestante}",
                    resultado.VentaId.Value,
                    request.EventoId,
                    vendedorId,
                    request.CantidadEntradas,
                    resultado.ImporteTotal,
                    resultado.CupoRestante);

                return new RegistrarVentaResponseDto
                {
                    VentaId = resultado.VentaId.Value,
                    EventoId = request.EventoId,
                    CantidadEntradas = request.CantidadEntradas,
                    ImporteTotal = resultado.ImporteTotal,
                    CupoRestante = resultado.CupoRestante,
                    Mensaje = resultado.Mensaje
                };

            case 400:
                throw new BusinessRuleException(resultado.Mensaje);

            case 404:
                throw new NotFoundException(resultado.Mensaje);

            case 409:
                throw new ConflictException(resultado.Mensaje);

            default:
                throw new InvalidOperationException(
                    $"Respuesta inesperada del procedimiento sp_RegistrarVenta (Código {resultado.CodigoResultado}): {resultado.Mensaje}");
        }
    }

    public async Task<AnularVentaResponseDto> AnularVentaAsync(int ventaId, int adminId, CancellationToken ct = default)
    {
        if (ventaId <= 0)
        {
            throw new BusinessRuleException("El identificador de la venta debe ser mayor a cero.");
        }

        var resultado = await _ventaRepository.AnularVentaSpAsync(ventaId, adminId, ct);

        switch (resultado.CodigoResultado)
        {
            case 200:
                _logger.LogInformation("Venta {VentaId} anulada por Admin {AdminId}.", ventaId, adminId);
                return new AnularVentaResponseDto
                {
                    VentaId = ventaId,
                    Estado = EstadoVenta.Anulada,
                    Mensaje = resultado.Mensaje
                };

            case 403:
                throw new ForbiddenException(resultado.Mensaje);

            case 404:
                throw new NotFoundException(resultado.Mensaje);

            case 409:
                throw new ConflictException(resultado.Mensaje);

            default:
                throw new InvalidOperationException(
                    $"Respuesta inesperada del procedimiento sp_AnularVenta (Código {resultado.CodigoResultado}): {resultado.Mensaje}");
        }
    }

    public async Task<IReadOnlyList<VentaDto>> ListarVentasAsync(int usuarioId, string rol, CancellationToken ct = default)
    {
        if (string.Equals(rol, Roles.Admin, StringComparison.Ordinal))
        {
            return await _ventaRepository.ObtenerTodasAsync(ct);
        }

        if (string.Equals(rol, Roles.Vendedor, StringComparison.Ordinal))
        {
            return await _ventaRepository.ObtenerPorVendedorAsync(usuarioId, ct);
        }

        throw new ForbiddenException("Rol no autorizado para consultar ventas.");
    }

    public async Task<VentaDto> ObtenerVentaPorIdAsync(int ventaId, int usuarioId, string rol, CancellationToken ct = default)
    {
        var venta = await _ventaRepository.ObtenerPorIdAsync(ventaId, ct);
        if (venta is null)
        {
            throw new NotFoundException($"No se encontró la venta con Id {ventaId}.");
        }

        if (!string.Equals(rol, Roles.Admin, StringComparison.Ordinal) && venta.VendedorId != usuarioId)
        {
            throw new ForbiddenException("No tiene permisos para consultar ventas de otro vendedor.");
        }

        return venta;
    }
}
