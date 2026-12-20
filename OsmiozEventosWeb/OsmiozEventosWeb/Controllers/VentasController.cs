using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsmiozEventosWeb.Models.Ventas;
using OsmiozEventosWeb.Services;

namespace OsmiozEventosWeb.Controllers;

[Authorize]
public class VentasController : Controller
{
    private readonly IEventosApiClient _apiClient;

    public VentasController(IEventosApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var result = await _apiClient.ListarVentasAsync(ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ErrorMessage"] = "Tu sesión expiró. Inicia sesión nuevamente.";
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "No se pudieron obtener las ventas.";
            return View(new List<VentaModel>());
        }

        return View(result.Data);
    }

    [HttpGet]
    [Authorize(Roles = "Vendedor")]
    public async Task<IActionResult> Vender(int? eventoId, CancellationToken ct)
    {
        var vm = new RegistrarVentaViewModel
        {
            EventoId = eventoId ?? 0,
            CantidadEntradas = 1
        };

        var eventosResult = await _apiClient.ListarEventosAsync(null, null, null, null, 1, 100, ct);
        if (eventosResult.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        if (eventosResult.IsSuccess && eventosResult.Data is not null)
        {
            vm.EventosDisponibles = eventosResult.Data.Items;
        }
        else
        {
            TempData["ErrorMessage"] = eventosResult.ErrorMessage ?? "No se pudieron cargar los eventos.";
        }

        return View(vm);
    }

    [HttpPost]
    [Authorize(Roles = "Vendedor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Vender(RegistrarVentaViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await CargarEventosEnModeloAsync(model, ct);
            return View(model);
        }

        var result = await _apiClient.RegistrarVentaAsync(model.EventoId, model.CantidadEntradas, ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ErrorMessage"] = "Tu sesión expiró. Inicia sesión nuevamente.";
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = $"Venta rechazada: {result.ErrorMessage}";
            await CargarEventosEnModeloAsync(model, ct);
            return View(model);
        }

        model.UltimaVentaExitosa = result.Data;
        TempData["SuccessMessage"] =
            $"{result.Data.Mensaje} Venta #{result.Data.VentaId} | Entradas: {result.Data.CantidadEntradas} | Importe total (calculado por servidor): S/ {result.Data.ImporteTotal:N2} | Cupo restante: {result.Data.CupoRestante}.";

        await CargarEventosEnModeloAsync(model, ct);
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(int id, CancellationToken ct)
    {
        var result = await _apiClient.AnularVentaAsync(id, ct);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = $"No se pudo anular la venta #{id}: {result.ErrorMessage}";
        }
        else
        {
            TempData["SuccessMessage"] = $"Venta #{id}: {result.Data.Mensaje}";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarEventosEnModeloAsync(RegistrarVentaViewModel model, CancellationToken ct)
    {
        var eventosResult = await _apiClient.ListarEventosAsync(null, null, null, null, 1, 100, ct);
        if (eventosResult.IsSuccess && eventosResult.Data is not null)
        {
            model.EventosDisponibles = eventosResult.Data.Items;
        }
    }
}
