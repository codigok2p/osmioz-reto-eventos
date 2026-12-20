using Microsoft.Extensions.Logging;
using Moq;
using OsmiozRetoEventos.Application.DTOs.Auth;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Application.Interfaces.Security;
using OsmiozRetoEventos.Application.Services;
using OsmiozRetoEventos.Domain.Constants;
using OsmiozRetoEventos.Domain.Entities;
using OsmiozRetoEventos.Domain.Exceptions;

namespace OsmiozRetoEventos.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUsuarioRepository> _usuarioRepoMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<IJwtTokenGenerator> _jwtGeneratorMock = new();
    private readonly Mock<ILogger<AuthService>> _loggerMock = new();

    private AuthService CrearServicio() =>
        new(_usuarioRepoMock.Object, _passwordHasherMock.Object, _jwtGeneratorMock.Object, _loggerMock.Object);

    [Fact]
    public async Task LoginAsync_ConCredencialesValidas_RetornaTokenYDatosUsuario()
    {
        var usuario = new Usuario
        {
            Id = 2,
            NombreCompleto = "Carlos Vendedor",
            Email = "vendedor1@eventos.com",
            PasswordHash = "hashed_pwd",
            Rol = Roles.Vendedor,
            Activo = true
        };

        var expiracion = DateTime.UtcNow.AddHours(2);

        _usuarioRepoMock
            .Setup(r => r.ObtenerPorEmailAsync("vendedor1@eventos.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        _passwordHasherMock
            .Setup(h => h.Verify("Vendedor123!", "hashed_pwd"))
            .Returns(true);
        _jwtGeneratorMock
            .Setup(g => g.GenerateToken(usuario))
            .Returns(("jwt-token-valido", expiracion));

        var service = CrearServicio();

        var resultado = await service.LoginAsync(new LoginRequestDto
        {
            Email = "  Vendedor1@Eventos.com ",
            Password = "Vendedor123!"
        });

        Assert.Equal("jwt-token-valido", resultado.Token);
        Assert.Equal(2, resultado.UsuarioId);
        Assert.Equal(Roles.Vendedor, resultado.Rol);
        Assert.Equal(expiracion, resultado.ExpirationUtc);
    }

    [Fact]
    public async Task LoginAsync_ConPasswordIncorrecto_LanzaUnauthorizedDomainException()
    {
        var usuario = new Usuario
        {
            Id = 1,
            Email = "admin@eventos.com",
            PasswordHash = "hashed_pwd",
            Rol = Roles.Admin,
            Activo = true
        };

        _usuarioRepoMock
            .Setup(r => r.ObtenerPorEmailAsync("admin@eventos.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        _passwordHasherMock
            .Setup(h => h.Verify("ClaveIncorrecta", "hashed_pwd"))
            .Returns(false);

        var service = CrearServicio();

        await Assert.ThrowsAsync<UnauthorizedDomainException>(() =>
            service.LoginAsync(new LoginRequestDto
            {
                Email = "admin@eventos.com",
                Password = "ClaveIncorrecta"
            }));
    }

    [Fact]
    public async Task LoginAsync_ConUsuarioInactivo_LanzaUnauthorizedDomainException()
    {
        var usuario = new Usuario
        {
            Id = 3,
            Email = "inactivo@eventos.com",
            PasswordHash = "hashed_pwd",
            Rol = Roles.Vendedor,
            Activo = false
        };

        _usuarioRepoMock
            .Setup(r => r.ObtenerPorEmailAsync("inactivo@eventos.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);

        var service = CrearServicio();

        await Assert.ThrowsAsync<UnauthorizedDomainException>(() =>
            service.LoginAsync(new LoginRequestDto
            {
                Email = "inactivo@eventos.com",
                Password = "Vendedor123!"
            }));
    }
}
