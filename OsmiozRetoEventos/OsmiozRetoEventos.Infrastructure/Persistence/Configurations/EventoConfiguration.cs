using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OsmiozRetoEventos.Domain.Entities;

namespace OsmiozRetoEventos.Infrastructure.Persistence.Configurations;

public class EventoConfiguration : IEntityTypeConfiguration<Evento>
{
    public void Configure(EntityTypeBuilder<Evento> builder)
    {
        builder.ToTable("Eventos", "dbo");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.FechaEvento)
            .IsRequired()
            .HasPrecision(0);

        builder.Property(e => e.PrecioEntrada)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(e => e.CapacidadTotal)
            .IsRequired();

        builder.Property(e => e.Estado)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.FechaCreacion)
            .IsRequired()
            .HasPrecision(0);
    }
}
