using OsmiozRetoEventos.Domain.Constants;

namespace OsmiozRetoEventos.Domain.Entities;

public class Venta
{
    public int Id { get; set; }
    public int EventoId { get; set; }
    public int VendedorId { get; set; }
    public int CantidadEntradas { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal ImporteTotal { get; set; }
    public string Estado { get; set; } = EstadoVenta.Confirmada;
    public DateTime FechaVenta { get; set; } = DateTime.UtcNow;
    public DateTime? FechaAnulacion { get; set; }
    public int? AnuladoPorId { get; set; }

    public Evento? Evento { get; set; }
    public Usuario? Vendedor { get; set; }
    public Usuario? AnuladoPor { get; set; }
}
