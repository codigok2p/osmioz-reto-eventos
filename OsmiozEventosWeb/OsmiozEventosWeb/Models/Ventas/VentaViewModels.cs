using System.ComponentModel.DataAnnotations;
using OsmiozEventosWeb.Models.Eventos;

namespace OsmiozEventosWeb.Models.Ventas;

public class VentaModel
{
    public int Id { get; set; }
    public int EventoId { get; set; }
    public string EventoNombre { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public int VendedorId { get; set; }
    public string VendedorNombre { get; set; } = string.Empty;
    public int CantidadEntradas { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal ImporteTotal { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaVenta { get; set; }
    public DateTime? FechaAnulacion { get; set; }
    public int? AnuladoPorId { get; set; }
    public string? AnuladoPorNombre { get; set; }
}

public class RegistrarVentaViewModel
{
    [Required(ErrorMessage = "Debes seleccionar un evento.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un evento válido.")]
    [Display(Name = "Evento")]
    public int EventoId { get; set; }

    [Required(ErrorMessage = "Debes indicar la cantidad de entradas.")]
    [Range(1, 100000, ErrorMessage = "La cantidad de entradas debe ser mayor a cero.")]
    [Display(Name = "Cantidad de entradas")]
    public int CantidadEntradas { get; set; } = 1;

    public List<EventoModel> EventosDisponibles { get; set; } = new();
    public RegistrarVentaResultModel? UltimaVentaExitosa { get; set; }
}

public class RegistrarVentaResultModel
{
    public int VentaId { get; set; }
    public int EventoId { get; set; }
    public int CantidadEntradas { get; set; }
    public decimal ImporteTotal { get; set; }
    public int CupoRestante { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}

public class AnularVentaResultModel
{
    public int VentaId { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
}
