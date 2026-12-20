using Microsoft.Extensions.Logging;
using Moq;
using OsmiozRetoEventos.Application.DTOs.Ventas;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Application.Services;
using OsmiozRetoEventos.Domain.Constants;
using OsmiozRetoEventos.Domain.Exceptions;

namespace OsmiozRetoEventos.Tests;

public class VentaServiceTests
{
    private readonly Mock<IVentaRepository> _ventaRepoMock = new();
    private readonly Mock<ILogger<VentaService>> _loggerMock = new();

    private VentaService CrearServicio() => new(_ventaRepoMock.Object, _loggerMock.Object);

    [Fact]
    public async Task RegistrarVentaAsync_CuandoSpRetorna201_RetornaImporteServidorYUsaVendedorDelToken()
    {
        const int vendedorDelToken = 7;
        var request = new RegistrarVentaRequestDto { EventoId = 1, CantidadEntradas = 3 };

        _ventaRepoMock
            .Setup(r => r.RegistrarVentaSpAsync(1, vendedorDelToken, 3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredProcedureVentaResult
            {
                VentaId = 42,
                ImporteTotal = 360.00m,
                CupoRestante = 2,
                CodigoResultado = 201,
                Mensaje = "Venta registrada correctamente."
            });

        var service = CrearServicio();
        var resultado = await service.RegistrarVentaAsync(vendedorDelToken, request);

        Assert.Equal(42, resultado.VentaId);
        Assert.Equal(360.00m, resultado.ImporteTotal);
        Assert.Equal(2, resultado.CupoRestante);
        _ventaRepoMock.Verify(
            r => r.RegistrarVentaSpAsync(1, vendedorDelToken, 3, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RegistrarVentaAsync_CuandoCupoInsuficiente409_LanzaConflictException()
    {
        _ventaRepoMock
            .Setup(r => r.RegistrarVentaSpAsync(1, 2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredProcedureVentaResult
            {
                CodigoResultado = 409,
                CupoRestante = 5,
                Mensaje = "Cupo insuficiente. Entradas disponibles: 5."
            });

        var service = CrearServicio();

        var ex = await Assert.ThrowsAsync<ConflictException>(() =>
            service.RegistrarVentaAsync(2, new RegistrarVentaRequestDto { EventoId = 1, CantidadEntradas = 10 }));

        Assert.Contains("Cupo insuficiente", ex.Message);
    }

    [Fact]
    public async Task RegistrarVentaAsync_CuandoEventoInactivoOPasado400_LanzaBusinessRuleException()
    {
        _ventaRepoMock
            .Setup(r => r.RegistrarVentaSpAsync(2, 2, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredProcedureVentaResult
            {
                CodigoResultado = 400,
                Mensaje = "No se pueden vender entradas para un evento inactivo."
            });

        var service = CrearServicio();

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.RegistrarVentaAsync(2, new RegistrarVentaRequestDto { EventoId = 2, CantidadEntradas = 1 }));

        Assert.Contains("inactivo", ex.Message);
    }

    [Fact]
    public async Task AnularVentaAsync_CuandoYaEstaAnulada409_LanzaConflictException()
    {
        _ventaRepoMock
            .Setup(r => r.AnularVentaSpAsync(10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredProcedureAnulacionResult
            {
                CodigoResultado = 409,
                Mensaje = "La venta ya fue anulada anteriormente."
            });

        var service = CrearServicio();

        var ex = await Assert.ThrowsAsync<ConflictException>(() => service.AnularVentaAsync(10, 1));
        Assert.Contains("ya fue anulada", ex.Message);
    }

    [Fact]
    public async Task AnularVentaAsync_CuandoSpRetorna200_RetornaVentaAnulada()
    {
        _ventaRepoMock
            .Setup(r => r.AnularVentaSpAsync(10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredProcedureAnulacionResult
            {
                CodigoResultado = 200,
                Mensaje = "Venta anulada correctamente. Las entradas fueron devueltas al cupo."
            });

        var service = CrearServicio();
        var resultado = await service.AnularVentaAsync(10, 1);

        Assert.Equal(10, resultado.VentaId);
        Assert.Equal(EstadoVenta.Anulada, resultado.Estado);
    }

    [Fact]
    public async Task ListarVentasAsync_CuandoEsVendedor_SoloConsultaSusPropiasVentas()
    {
        var ventasPropias = new List<VentaDto>
        {
            new() { Id = 1, VendedorId = 5, EventoNombre = "Rock", CantidadEntradas = 2, ImporteTotal = 240m }
        };

        _ventaRepoMock
            .Setup(r => r.ObtenerPorVendedorAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ventasPropias);

        var service = CrearServicio();
        var resultado = await service.ListarVentasAsync(5, Roles.Vendedor);

        Assert.Single(resultado);
        _ventaRepoMock.Verify(r => r.ObtenerPorVendedorAsync(5, It.IsAny<CancellationToken>()), Times.Once);
        _ventaRepoMock.Verify(r => r.ObtenerTodasAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ListarVentasAsync_CuandoEsAdmin_ConsultaTodasLasVentas()
    {
        var todas = new List<VentaDto>
        {
            new() { Id = 1, VendedorId = 2 },
            new() { Id = 2, VendedorId = 3 }
        };

        _ventaRepoMock
            .Setup(r => r.ObtenerTodasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(todas);

        var service = CrearServicio();
        var resultado = await service.ListarVentasAsync(1, Roles.Admin);

        Assert.Equal(2, resultado.Count);
        _ventaRepoMock.Verify(r => r.ObtenerTodasAsync(It.IsAny<CancellationToken>()), Times.Once);
        _ventaRepoMock.Verify(r => r.ObtenerPorVendedorAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerVentaPorIdAsync_CuandoVendedorIntentaVerVentaAjena_LanzaForbiddenException()
    {
        _ventaRepoMock
            .Setup(r => r.ObtenerPorIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new VentaDto { Id = 99, VendedorId = 3 });

        var service = CrearServicio();

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.ObtenerVentaPorIdAsync(99, usuarioId: 2, rol: Roles.Vendedor));
    }
}
