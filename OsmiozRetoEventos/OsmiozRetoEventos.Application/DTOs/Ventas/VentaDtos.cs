using System.ComponentModel.DataAnnotations;

namespace OsmiozRetoEventos.Application.DTOs.Ventas;

/// <summary>
/// DTO de solicitud para registrar una venta.
/// Por seguridad no acepta VendedorId ni ImporteTotal:
/// el vendedor se obtiene del JWT y el importe se calcula en el servidor.
/// </summary>
public class RegistrarVentaRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe especificar un evento válido.")]
    public int EventoId { get; set; }

    [Range(1, 100000, ErrorMessage = "La cantidad de entradas debe ser mayor a cero.")]
    public int CantidadEntradas { get; set; }
}

public class RegistrarVentaResponseDto
{
    public int VentaId { get; init; }
    public int EventoId { get; init; }
    public int CantidadEntradas { get; init; }
    public decimal ImporteTotal { get; init; }
    public int CupoRestante { get; init; }
    public string Mensaje { get; init; } = string.Empty;
}

public class VentaDto
{
    public int Id { get; init; }
    public int EventoId { get; init; }
    public string EventoNombre { get; init; } = string.Empty;
    public DateTime FechaEvento { get; init; }
    public int VendedorId { get; init; }
    public string VendedorNombre { get; init; } = string.Empty;
    public int CantidadEntradas { get; init; }
    public decimal PrecioUnitario { get; init; }
    public decimal ImporteTotal { get; init; }
    public string Estado { get; init; } = string.Empty;
    public DateTime FechaVenta { get; init; }
    public DateTime? FechaAnulacion { get; init; }
    public int? AnuladoPorId { get; init; }
    public string? AnuladoPorNombre { get; init; }
}

public class AnularVentaResponseDto
{
    public int VentaId { get; init; }
    public string Estado { get; init; } = string.Empty;
    public string Mensaje { get; init; } = string.Empty;
}

public class StoredProcedureVentaResult
{
    public int? VentaId { get; init; }
    public decimal ImporteTotal { get; init; }
    public int CupoRestante { get; init; }
    public int CodigoResultado { get; init; }
    public string Mensaje { get; init; } = string.Empty;
}

public class StoredProcedureAnulacionResult
{
    public int CodigoResultado { get; init; }
    public string Mensaje { get; init; } = string.Empty;
}
