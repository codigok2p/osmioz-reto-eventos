using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsmiozEventosWeb.Models.Eventos;
using OsmiozEventosWeb.Services;

namespace OsmiozEventosWeb.Controllers;

[Authorize]
public class EventosController : Controller
{
    private readonly IEventosApiClient _apiClient;

    public EventosController(IEventosApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? nombre,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? estado,
        int page = 1,
        int pageSize = 6,
        CancellationToken ct = default)
    {
        var vm = new EventoListViewModel
        {
            Nombre = nombre,
            FechaDesde = fechaDesde,
            FechaHasta = fechaHasta,
            Estado = estado,
            Page = page < 1 ? 1 : page,
            PageSize = pageSize
        };

        var result = await _apiClient.ListarEventosAsync(nombre, fechaDesde, fechaHasta, estado, vm.Page, vm.PageSize, ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ErrorMessage"] = "Tu sesión expiró. Inicia sesión nuevamente.";
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "No se pudieron cargar los eventos.";
            return View(vm);
        }

        vm.Resultado = result.Data;
        return View(vm);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Crear()
    {
        return View(new EventoFormViewModel
        {
            FechaEvento = DateTime.UtcNow.AddDays(15).Date.AddHours(20),
            PrecioEntrada = 50.00m,
            CapacidadTotal = 50,
            Estado = "Activo"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(EventoFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _apiClient.CrearEventoAsync(model, ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "No se pudo crear el evento.");
            return View(model);
        }

        TempData["SuccessMessage"] = $"Evento '{result.Data.Nombre}' creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var result = await _apiClient.ObtenerEventoPorIdAsync(id, ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Evento no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        var e = result.Data;
        return View(new EventoFormViewModel
        {
            Id = e.Id,
            Nombre = e.Nombre,
            FechaEvento = e.FechaEvento,
            PrecioEntrada = e.PrecioEntrada,
            CapacidadTotal = e.CapacidadTotal,
            Estado = e.Estado
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, EventoFormViewModel model, CancellationToken ct)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _apiClient.ActualizarEventoAsync(id, model, ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "No se pudo actualizar el evento.");
            return View(model);
        }

        TempData["SuccessMessage"] = $"Evento '{result.Data.Nombre}' actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado, CancellationToken ct)
    {
        var result = await _apiClient.CambiarEstadoEventoAsync(id, nuevoEstado, ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "No se pudo cambiar el estado del evento.";
        }
        else
        {
            TempData["SuccessMessage"] = $"El evento '{result.Data.Nombre}' ahora está en estado {result.Data.Estado}.";
        }

        return RedirectToAction(nameof(Index));
    }
}
