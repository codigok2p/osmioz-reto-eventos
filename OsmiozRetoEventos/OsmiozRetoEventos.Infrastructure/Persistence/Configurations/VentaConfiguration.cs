using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OsmiozRetoEventos.Domain.Entities;

namespace OsmiozRetoEventos.Infrastructure.Persistence.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("Ventas", "dbo");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.CantidadEntradas)
            .IsRequired();

        builder.Property(v => v.PrecioUnitario)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(v => v.ImporteTotal)
            .IsRequired()
            .HasColumnType("decimal(12,2)");

        builder.Property(v => v.Estado)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(v => v.FechaVenta)
            .IsRequired()
            .HasPrecision(0);

        builder.Property(v => v.FechaAnulacion)
            .HasPrecision(0);

        builder.HasOne(v => v.Evento)
            .WithMany(e => e.Ventas)
            .HasForeignKey(v => v.EventoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Vendedor)
            .WithMany(u => u.VentasRealizadas)
            .HasForeignKey(v => v.VendedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.AnuladoPor)
            .WithMany(u => u.VentasAnuladas)
            .HasForeignKey(v => v.AnuladoPorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
