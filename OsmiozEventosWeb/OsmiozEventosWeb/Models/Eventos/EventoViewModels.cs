using System.ComponentModel.DataAnnotations;

namespace OsmiozEventosWeb.Models.Eventos;

public class EventoModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public decimal PrecioEntrada { get; set; }
    public int CapacidadTotal { get; set; }
    public int EntradasVendidas { get; set; }
    public int EntradasAnuladas { get; set; }
    public int EntradasDisponibles { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public bool DisponibleParaVenta { get; set; }
}

public class PagedResultModel<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}

public class EventoListViewModel
{
    public string? Nombre { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public string? Estado { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 6;
    public PagedResultModel<EventoModel> Resultado { get; set; } = new();
}

public class EventoFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
    [Display(Name = "Nombre del evento")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha del evento es obligatoria.")]
    [Display(Name = "Fecha y hora del evento (UTC)")]
    public DateTime FechaEvento { get; set; } = DateTime.UtcNow.AddDays(15);

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0, 99999999.99, ErrorMessage = "El precio no puede ser negativo.")]
    [Display(Name = "Precio de entrada")]
    public decimal PrecioEntrada { get; set; }

    [Required(ErrorMessage = "La capacidad total es obligatoria.")]
    [Range(1, 1000000, ErrorMessage = "La capacidad total debe ser mayor a cero.")]
    [Display(Name = "Capacidad total")]
    public int CapacidadTotal { get; set; } = 50;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = "Activo";
}
