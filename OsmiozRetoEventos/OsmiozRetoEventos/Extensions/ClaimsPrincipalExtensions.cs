using System.Security.Claims;
using OsmiozRetoEventos.Domain.Exceptions;

namespace OsmiozRetoEventos.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUsuarioId(this ClaimsPrincipal user)
    {
        var claimValue = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(claimValue) || !int.TryParse(claimValue, out var usuarioId) || usuarioId <= 0)
        {
            throw new UnauthorizedDomainException("Token inválido: no contiene un identificador de usuario válido.");
        }

        return usuarioId;
    }

    public static string GetRol(this ClaimsPrincipal user)
    {
        var rol = user.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrWhiteSpace(rol))
        {
            throw new UnauthorizedDomainException("Token inválido: no contiene un rol válido.");
        }

        return rol;
    }
}
