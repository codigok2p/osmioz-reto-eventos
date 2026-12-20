using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsmiozRetoEventos.Application.DTOs.Common;
using OsmiozRetoEventos.Application.DTOs.Eventos;
using OsmiozRetoEventos.Application.Interfaces.Services;
using OsmiozRetoEventos.Domain.Constants;

namespace OsmiozRetoEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventosController : ControllerBase
{
    private readonly IEventoService _eventoService;

    public EventosController(IEventoService eventoService)
    {
        _eventoService = eventoService;
    }

    /// <summary>
    /// Lista eventos con entradas disponibles, filtros por nombre/fecha/estado y paginación resuelta en BD.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Vendedor}")]
    [ProducesResponseType(typeof(PagedResultDto<EventoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResultDto<EventoDto>>> Listar(
        [FromQuery] EventoFilterDto filtro,
        CancellationToken ct)
    {
        var resultado = await _eventoService.ListarAsync(filtro, ct);
        return Ok(resultado);
    }

    /// <summary>
    /// Obtiene el detalle de un evento por su identificador incluyendo cupo disponible.
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Vendedor}")]
    [ProducesResponseType(typeof(EventoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<EventoDto>> ObtenerPorId(int id, CancellationToken ct)
    {
        var evento = await _eventoService.ObtenerPorIdAsync(id, ct);
        return Ok(evento);
    }

    /// <summary>
    /// Crea un nuevo evento. Exclusivo para usuarios con rol Admin.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(EventoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EventoDto>> Crear(
        [FromBody] CrearEventoRequestDto request,
        CancellationToken ct)
    {
        var creado = await _eventoService.CrearAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>
    /// Actualiza los datos de un evento existente. Exclusivo para usuarios con rol Admin.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(EventoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EventoDto>> Actualizar(
        int id,
        [FromBody] ActualizarEventoRequestDto request,
        CancellationToken ct)
    {
        var actualizado = await _eventoService.ActualizarAsync(id, request, ct);
        return Ok(actualizado);
    }

    /// <summary>
    /// Cambia el estado de un evento (Activo / Inactivo). Exclusivo para rol Admin.
    /// </summary>
    [HttpPatch("{id:int}/estado")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(EventoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EventoDto>> CambiarEstado(
        int id,
        [FromBody] CambiarEstadoEventoRequestDto request,
        CancellationToken ct)
    {
        var actualizado = await _eventoService.CambiarEstadoAsync(id, request.Estado, ct);
        return Ok(actualizado);
    }

    /// <summary>
    /// Desactiva un evento (Estado = Inactivo). Exclusivo para rol Admin.
    /// </summary>
    [HttpPatch("{id:int}/desactivar")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(EventoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EventoDto>> Desactivar(int id, CancellationToken ct)
    {
        var actualizado = await _eventoService.CambiarEstadoAsync(id, EstadoEvento.Inactivo, ct);
        return Ok(actualizado);
    }
}
