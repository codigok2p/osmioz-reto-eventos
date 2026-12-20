using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using OsmiozRetoEventos.Application.DTOs.Eventos;
using OsmiozRetoEventos.Application.Services;
using OsmiozRetoEventos.Domain.Constants;
using OsmiozRetoEventos.Domain.Entities;
using OsmiozRetoEventos.Domain.Exceptions;
using OsmiozRetoEventos.Infrastructure.Persistence;
using OsmiozRetoEventos.Infrastructure.Repositories;

namespace OsmiozRetoEventos.Tests;

public class EventoServiceAndRepositoryTests
{
    private static RetoEventosDbContext CrearDbContextEnMemoria(string dbName)
    {
        var options = new DbContextOptionsBuilder<RetoEventosDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new RetoEventosDbContext(options);
    }

    [Fact]
    public async Task ListarAsync_CalculaCupoDisponibleRestandoConfirmadasYDevolviendoAnuladas()
    {
        await using var db = CrearDbContextEnMemoria(nameof(ListarAsync_CalculaCupoDisponibleRestandoConfirmadasYDevolviendoAnuladas));

        var vendedor = new Usuario
        {
            Id = 2,
            NombreCompleto = "Carlos",
            Email = "vendedor1@eventos.com",
            PasswordHash = "hash",
            Rol = Roles.Vendedor,
            Activo = true
        };

        var evento = new Evento
        {
            Id = 1,
            Nombre = "Concierto Rock",
            FechaEvento = DateTime.UtcNow.AddDays(30),
            PrecioEntrada = 120m,
            CapacidadTotal = 5,
            Estado = EstadoEvento.Activo
        };

        db.Usuarios.Add(vendedor);
        db.Eventos.Add(evento);
        db.Ventas.AddRange(
            new Venta
            {
                Id = 1,
                EventoId = 1,
                VendedorId = 2,
                CantidadEntradas = 3,
                PrecioUnitario = 120m,
                ImporteTotal = 360m,
                Estado = EstadoVenta.Confirmada
            },
            new Venta
            {
                Id = 2,
                EventoId = 1,
                VendedorId = 2,
                CantidadEntradas = 2,
                PrecioUnitario = 120m,
                ImporteTotal = 240m,
                Estado = EstadoVenta.Anulada
            });

        await db.SaveChangesAsync();

        var repo = new EventoRepository(db);
        var service = new EventoService(repo, Mock.Of<ILogger<EventoService>>());

        var resultado = await service.ListarAsync(new EventoFilterDto { Page = 1, PageSize = 10 });

        var dto = Assert.Single(resultado.Items);
        Assert.Equal(5, dto.CapacidadTotal);
        Assert.Equal(3, dto.EntradasVendidas);
        Assert.Equal(2, dto.EntradasAnuladas);
        Assert.Equal(2, dto.EntradasDisponibles);
        Assert.True(dto.DisponibleParaVenta);
    }

    [Fact]
    public async Task ListarAsync_FiltraPorNombreYFechaYPaginaCorrectamente()
    {
        await using var db = CrearDbContextEnMemoria(nameof(ListarAsync_FiltraPorNombreYFechaYPaginaCorrectamente));

        var baseDate = new DateTime(2027, 5, 10, 20, 0, 0, DateTimeKind.Utc);
        db.Eventos.AddRange(
            new Evento { Id = 1, Nombre = "Rock Fest Lima", FechaEvento = baseDate, PrecioEntrada = 100m, CapacidadTotal = 50, Estado = EstadoEvento.Activo },
            new Evento { Id = 2, Nombre = "Rock Sinfónico", FechaEvento = baseDate.AddDays(5), PrecioEntrada = 120m, CapacidadTotal = 30, Estado = EstadoEvento.Activo },
            new Evento { Id = 3, Nombre = "Rock Indie", FechaEvento = baseDate.AddDays(10), PrecioEntrada = 80m, CapacidadTotal = 40, Estado = EstadoEvento.Activo },
            new Evento { Id = 4, Nombre = "Feria de Café", FechaEvento = baseDate.AddDays(2), PrecioEntrada = 30m, CapacidadTotal = 100, Estado = EstadoEvento.Activo });

        await db.SaveChangesAsync();

        var repo = new EventoRepository(db);
        var service = new EventoService(repo, Mock.Of<ILogger<EventoService>>());

        var pagina1 = await service.ListarAsync(new EventoFilterDto
        {
            Nombre = "Rock",
            FechaDesde = baseDate,
            FechaHasta = baseDate.AddDays(10),
            Page = 1,
            PageSize = 2
        });

        Assert.Equal(3, pagina1.TotalCount);
        Assert.Equal(2, pagina1.TotalPages);
        Assert.Equal(2, pagina1.Items.Count);
        Assert.True(pagina1.HasNextPage);
        Assert.False(pagina1.HasPreviousPage);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoCapacidadNuevaEsMenorAVendidasConfirmadas_LanzaConflictException()
    {
        await using var db = CrearDbContextEnMemoria(nameof(ActualizarAsync_CuandoCapacidadNuevaEsMenorAVendidasConfirmadas_LanzaConflictException));

        db.Eventos.Add(new Evento
        {
            Id = 1,
            Nombre = "Evento VIP",
            FechaEvento = DateTime.UtcNow.AddDays(20),
            PrecioEntrada = 200m,
            CapacidadTotal = 10,
            Estado = EstadoEvento.Activo
        });
        db.Ventas.Add(new Venta
        {
            Id = 1,
            EventoId = 1,
            VendedorId = 2,
            CantidadEntradas = 6,
            PrecioUnitario = 200m,
            ImporteTotal = 1200m,
            Estado = EstadoVenta.Confirmada
        });
        await db.SaveChangesAsync();

        var repo = new EventoRepository(db);
        var service = new EventoService(repo, Mock.Of<ILogger<EventoService>>());

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.ActualizarAsync(1, new ActualizarEventoRequestDto
            {
                Nombre = "Evento VIP",
                FechaEvento = DateTime.UtcNow.AddDays(20),
                PrecioEntrada = 200m,
                CapacidadTotal = 4,
                Estado = EstadoEvento.Activo
            }));
    }
}
