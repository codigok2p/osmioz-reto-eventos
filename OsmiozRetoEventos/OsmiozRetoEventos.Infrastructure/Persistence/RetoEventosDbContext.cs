using Microsoft.EntityFrameworkCore;
using OsmiozRetoEventos.Domain.Entities;

namespace OsmiozRetoEventos.Infrastructure.Persistence;

public class RetoEventosDbContext : DbContext
{
    public RetoEventosDbContext(DbContextOptions<RetoEventosDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Venta> Ventas => Set<Venta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RetoEventosDbContext).Assembly);
    }
}
