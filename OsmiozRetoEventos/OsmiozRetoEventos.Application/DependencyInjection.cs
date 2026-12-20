using Microsoft.Extensions.DependencyInjection;
using OsmiozRetoEventos.Application.Interfaces.Services;
using OsmiozRetoEventos.Application.Services;

namespace OsmiozRetoEventos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEventoService, EventoService>();
        services.AddScoped<IVentaService, VentaService>();

        return services;
    }
}
