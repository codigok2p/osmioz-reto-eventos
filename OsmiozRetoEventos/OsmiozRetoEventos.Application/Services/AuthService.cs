using Microsoft.Extensions.Logging;
using OsmiozRetoEventos.Application.DTOs.Auth;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Application.Interfaces.Security;
using OsmiozRetoEventos.Application.Interfaces.Services;
using OsmiozRetoEventos.Domain.Exceptions;

namespace OsmiozRetoEventos.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<AuthService> logger)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObtenerPorEmailAsync(emailNormalizado, ct);

        if (usuario is null || !usuario.Activo || !_passwordHasher.Verify(request.Password, usuario.PasswordHash))
        {
            _logger.LogWarning("Intento de inicio de sesión fallido para el correo {Email}", emailNormalizado);
            throw new UnauthorizedDomainException("Credenciales inválidas o usuario inactivo.");
        }

        var (token, expirationUtc) = _jwtTokenGenerator.GenerateToken(usuario);

        _logger.LogInformation("Usuario {UsuarioId} ({Rol}) autenticado correctamente.", usuario.Id, usuario.Rol);

        return new LoginResponseDto
        {
            Token = token,
            ExpirationUtc = expirationUtc,
            UsuarioId = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Email = usuario.Email,
            Rol = usuario.Rol
        };
    }
}
