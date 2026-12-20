namespace OsmiozRetoEventos.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<Venta> VentasRealizadas { get; set; } = new List<Venta>();
    public ICollection<Venta> VentasAnuladas { get; set; } = new List<Venta>();
}
