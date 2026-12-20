using System.Net.Http.Json;
using System.Text.Json;
using OsmiozEventosWeb.Models;
using OsmiozEventosWeb.Models.Auth;
using OsmiozEventosWeb.Models.Eventos;
using OsmiozEventosWeb.Models.Ventas;

namespace OsmiozEventosWeb.Services;

public interface IEventosApiClient
{
    Task<ApiResult<LoginApiResponseModel>> LoginAsync(string email, string password, CancellationToken ct = default);
    Task<ApiResult<PagedResultModel<EventoModel>>> ListarEventosAsync(
        string? nombre,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? estado,
        int page,
        int pageSize,
        CancellationToken ct = default);
    Task<ApiResult<EventoModel>> ObtenerEventoPorIdAsync(int id, CancellationToken ct = default);
    Task<ApiResult<EventoModel>> CrearEventoAsync(EventoFormViewModel model, CancellationToken ct = default);
    Task<ApiResult<EventoModel>> ActualizarEventoAsync(int id, EventoFormViewModel model, CancellationToken ct = default);
    Task<ApiResult<EventoModel>> CambiarEstadoEventoAsync(int id, string estado, CancellationToken ct = default);
    Task<ApiResult<RegistrarVentaResultModel>> RegistrarVentaAsync(int eventoId, int cantidadEntradas, CancellationToken ct = default);
    Task<ApiResult<List<VentaModel>>> ListarVentasAsync(CancellationToken ct = default);
    Task<ApiResult<AnularVentaResultModel>> AnularVentaAsync(int ventaId, CancellationToken ct = default);
}

public class EventosApiClient : IEventosApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ILogger<EventosApiClient> _logger;

    public EventosApiClient(HttpClient httpClient, ILogger<EventosApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Task<ApiResult<LoginApiResponseModel>> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        return SendAsync<LoginApiResponseModel>(
            () => _httpClient.PostAsJsonAsync("api/auth/login", new { email, password }, ct),
            ct);
    }

    public Task<ApiResult<PagedResultModel<EventoModel>>> ListarEventosAsync(
        string? nombre,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? estado,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var queryParams = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(nombre))
            queryParams.Add($"nombre={Uri.EscapeDataString(nombre.Trim())}");
        if (fechaDesde.HasValue)
            queryParams.Add($"fechaDesde={Uri.EscapeDataString(fechaDesde.Value.ToString("yyyy-MM-dd"))}");
        if (fechaHasta.HasValue)
            queryParams.Add($"fechaHasta={Uri.EscapeDataString(fechaHasta.Value.ToString("yyyy-MM-dd"))}");
        if (!string.IsNullOrWhiteSpace(estado))
            queryParams.Add($"estado={Uri.EscapeDataString(estado)}");

        var url = $"api/eventos?{string.Join("&", queryParams)}";
        return SendAsync<PagedResultModel<EventoModel>>(() => _httpClient.GetAsync(url, ct), ct);
    }

    public Task<ApiResult<EventoModel>> ObtenerEventoPorIdAsync(int id, CancellationToken ct = default)
    {
        return SendAsync<EventoModel>(() => _httpClient.GetAsync($"api/eventos/{id}", ct), ct);
    }

    public Task<ApiResult<EventoModel>> CrearEventoAsync(EventoFormViewModel model, CancellationToken ct = default)
    {
        var payload = new
        {
            nombre = model.Nombre,
            fechaEvento = model.FechaEvento,
            precioEntrada = model.PrecioEntrada,
            capacidadTotal = model.CapacidadTotal,
            estado = model.Estado
        };

        return SendAsync<EventoModel>(() => _httpClient.PostAsJsonAsync("api/eventos", payload, ct), ct);
    }

    public Task<ApiResult<EventoModel>> ActualizarEventoAsync(int id, EventoFormViewModel model, CancellationToken ct = default)
    {
        var payload = new
        {
            nombre = model.Nombre,
            fechaEvento = model.FechaEvento,
            precioEntrada = model.PrecioEntrada,
            capacidadTotal = model.CapacidadTotal,
            estado = model.Estado
        };

        return SendAsync<EventoModel>(() => _httpClient.PutAsJsonAsync($"api/eventos/{id}", payload, ct), ct);
    }

    public Task<ApiResult<EventoModel>> CambiarEstadoEventoAsync(int id, string estado, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, $"api/eventos/{id}/estado")
        {
            Content = JsonContent.Create(new { estado })
        };

        return SendAsync<EventoModel>(() => _httpClient.SendAsync(request, ct), ct);
    }

    public Task<ApiResult<RegistrarVentaResultModel>> RegistrarVentaAsync(int eventoId, int cantidadEntradas, CancellationToken ct = default)
    {
        var payload = new
        {
            eventoId,
            cantidadEntradas
        };

        return SendAsync<RegistrarVentaResultModel>(() => _httpClient.PostAsJsonAsync("api/ventas", payload, ct), ct);
    }

    public Task<ApiResult<List<VentaModel>>> ListarVentasAsync(CancellationToken ct = default)
    {
        return SendAsync<List<VentaModel>>(() => _httpClient.GetAsync("api/ventas", ct), ct);
    }

    public Task<ApiResult<AnularVentaResultModel>> AnularVentaAsync(int ventaId, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, $"api/ventas/{ventaId}/anular");
        return SendAsync<AnularVentaResultModel>(() => _httpClient.SendAsync(request, ct), ct);
    }

    private async Task<ApiResult<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> action, CancellationToken ct)
    {
        try
        {
            using var response = await action();
            var statusCode = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
                if (data is null)
                {
                    return ApiResult<T>.Failure("La API respondió sin contenido.", statusCode);
                }

                return ApiResult<T>.Success(data, statusCode);
            }

            var errorMessage = await ExtractErrorMessageAsync(response, ct);
            return ApiResult<T>.Failure(errorMessage, statusCode);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "No fue posible comunicarse con la API de eventos.");
            return ApiResult<T>.Failure(
                "No se pudo conectar con la API backend. Verifica que el proyecto OsmiozRetoEventos.Api esté en ejecución.",
                503);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Failure("La solicitud a la API agotó el tiempo de espera.", 504);
        }
    }

    private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var raw = await response.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                var root = doc.RootElement;

                if (root.TryGetProperty("detail", out var detailProp) && !string.IsNullOrWhiteSpace(detailProp.GetString()))
                {
                    return detailProp.GetString()!;
                }

                if (root.TryGetProperty("errors", out var errorsProp) && errorsProp.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var field in errorsProp.EnumerateObject())
                    {
                        if (field.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var err in field.Value.EnumerateArray())
                            {
                                var msg = err.GetString();
                                if (!string.IsNullOrWhiteSpace(msg))
                                    messages.Add(msg);
                            }
                        }
                    }

                    if (messages.Count > 0)
                    {
                        return string.Join(" ", messages);
                    }
                }

                if (root.TryGetProperty("title", out var titleProp) && !string.IsNullOrWhiteSpace(titleProp.GetString()))
                {
                    return titleProp.GetString()!;
                }
            }
            catch (JsonException)
            {
                return raw;
            }
        }

        return (int)response.StatusCode switch
        {
            401 => "Tu sesión expiró o no estás autenticado. Inicia sesión nuevamente.",
            403 => "No tienes permisos suficientes para realizar esta acción.",
            404 => "El recurso solicitado no fue encontrado.",
            409 => "Conflicto al procesar la operación.",
            _ => $"Error en la solicitud (HTTP {(int)response.StatusCode})."
        };
    }
}
