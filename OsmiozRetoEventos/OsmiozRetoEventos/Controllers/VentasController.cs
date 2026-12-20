using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsmiozRetoEventos.Api.Extensions;
using OsmiozRetoEventos.Application.DTOs.Ventas;
using OsmiozRetoEventos.Application.Interfaces.Services;
using OsmiozRetoEventos.Domain.Constants;

namespace OsmiozRetoEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VentasController : ControllerBase
{
    private readonly IVentaService _ventaService;

    public VentasController(IVentaService ventaService)
    {
        _ventaService = ventaService;
    }

    /// <summary>
    /// Registra una nueva venta mediante el Stored Procedure sp_RegistrarVenta con control de cupo y concurrencia.
    /// Exclusivo para rol Vendedor. El VendedorId se toma del token JWT y el importe se calcula en el servidor.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = Roles.Vendedor)]
    [ProducesResponseType(typeof(RegistrarVentaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegistrarVentaResponseDto>> Registrar(
        [FromBody] RegistrarVentaRequestDto request,
        CancellationToken ct)
    {
        var vendedorId = User.GetUsuarioId();
        var resultado = await _ventaService.RegistrarVentaAsync(vendedorId, request, ct);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.VentaId }, resultado);
    }

    /// <summary>
    /// Lista las ventas: Admin visualiza todas; Vendedor visualiza únicamente sus propias ventas.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Vendedor}")]
    [ProducesResponseType(typeof(IReadOnlyList<VentaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<VentaDto>>> Listar(CancellationToken ct)
    {
        var usuarioId = User.GetUsuarioId();
        var rol = User.GetRol();

        var ventas = await _ventaService.ListarVentasAsync(usuarioId, rol, ct);
        return Ok(ventas);
    }

    /// <summary>
    /// Obtiene una venta por Id. Un Vendedor solo puede consultar sus propias ventas; Admin puede consultar cualquiera.
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Vendedor}")]
    [ProducesResponseType(typeof(VentaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VentaDto>> ObtenerPorId(int id, CancellationToken ct)
    {
        var usuarioId = User.GetUsuarioId();
        var rol = User.GetRol();

        var venta = await _ventaService.ObtenerVentaPorIdAsync(id, usuarioId, rol, ct);
        return Ok(venta);
    }

    /// <summary>
    /// Anula una venta de forma lógica una única vez y devuelve las entradas al cupo del evento.
    /// Exclusivo para rol Admin.
    /// </summary>
    [HttpPatch("{id:int}/anular")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(AnularVentaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AnularVentaResponseDto>> Anular(int id, CancellationToken ct)
    {
        var adminId = User.GetUsuarioId();
        var resultado = await _ventaService.AnularVentaAsync(id, adminId, ct);
        return Ok(resultado);
    }
}
