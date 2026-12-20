using OsmiozRetoEventos.Domain.Constants;

namespace OsmiozRetoEventos.Domain.Entities;

public class Evento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public decimal PrecioEntrada { get; set; }
    public int CapacidadTotal { get; set; }
    public string Estado { get; set; } = EstadoEvento.Activo;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();

    public int CalcularEntradasVendidas() =>
        Ventas.Where(v => v.Estado == EstadoVenta.Confirmada).Sum(v => v.CantidadEntradas);

    public int CalcularEntradasAnuladas() =>
        Ventas.Where(v => v.Estado == EstadoVenta.Anulada).Sum(v => v.CantidadEntradas);

    public int CalcularEntradasDisponibles() =>
        Math.Max(0, CapacidadTotal - CalcularEntradasVendidas());

    public bool EstaDisponibleParaVenta(DateTime utcNow) =>
        Estado == EstadoEvento.Activo &&
        FechaEvento > utcNow &&
        CalcularEntradasDisponibles() > 0;
}
