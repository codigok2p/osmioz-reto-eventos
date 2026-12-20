using System.ComponentModel.DataAnnotations;

namespace OsmiozRetoEventos.Application.DTOs.Eventos;

public class EventoDto
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public DateTime FechaEvento { get; init; }
    public decimal PrecioEntrada { get; init; }
    public int CapacidadTotal { get; init; }
    public int EntradasVendidas { get; init; }
    public int EntradasAnuladas { get; init; }
    public int EntradasDisponibles { get; init; }
    public string Estado { get; init; } = string.Empty;
    public DateTime FechaCreacion { get; init; }
    public bool DisponibleParaVenta { get; init; }
}

public class EventoFilterDto
{
    public string? Nombre { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public string? Estado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor o igual a 1.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int PageSize { get; set; } = 10;
}

public class CrearEventoRequestDto
{
    [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha del evento es obligatoria.")]
    public DateTime FechaEvento { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "El precio de entrada no puede ser negativo.")]
    public decimal PrecioEntrada { get; set; }

    [Range(1, 1000000, ErrorMessage = "La capacidad total debe ser mayor a cero.")]
    public int CapacidadTotal { get; set; }

    public string Estado { get; set; } = "Activo";
}

public class ActualizarEventoRequestDto
{
    [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha del evento es obligatoria.")]
    public DateTime FechaEvento { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "El precio de entrada no puede ser negativo.")]
    public decimal PrecioEntrada { get; set; }

    [Range(1, 1000000, ErrorMessage = "La capacidad total debe ser mayor a cero.")]
    public int CapacidadTotal { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = "Activo";
}

public class CambiarEstadoEventoRequestDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = string.Empty;
}
