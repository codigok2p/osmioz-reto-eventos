using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using OsmiozRetoEventos.Domain.Constants;
using OsmiozRetoEventos.Domain.Entities;
using OsmiozRetoEventos.Infrastructure.Security;

namespace OsmiozRetoEventos.Tests;

public class SecurityTests
{
    [Fact]
    public void BcryptPasswordHasher_HashYVerify_ValidaCorrectamente()
    {
        var hasher = new BcryptPasswordHasher();
        var hash = hasher.Hash("Admin123!");

        Assert.NotEqual("Admin123!", hash);
        Assert.True(hasher.Verify("Admin123!", hash));
        Assert.False(hasher.Verify("OtraClave!", hash));
    }

    [Theory]
    [InlineData("Admin123!", "$2a$11$BRDjps6pFzddBBe4khFbx.OqdMoV7u6O7obygPZ69fF/sL8X07i4C")]
    [InlineData("Vendedor123!", "$2a$11$oHwdgMHArUgufcI7sQSiruz7sqV1Og0apMk7/qkC8uBlbYTrNAxoi")]
    [InlineData("Vendedor123!", "$2a$11$7l9m0eEi.SanTR0JQJ6iruscMP2w.3SyjKJb17mi6SKkPeaLVfWjS")]
    public void BcryptPasswordHasher_ValidaHashesDelScriptSeed(string plainPassword, string seedHash)
    {
        var hasher = new BcryptPasswordHasher();
        Assert.True(hasher.Verify(plainPassword, seedHash));
    }

    [Fact]
    public void JwtTokenGenerator_GeneraTokenConClaimsDeUsuarioYRol()
    {
        var settings = Options.Create(new JwtSettings
        {
            Key = "ClaveDePruebaSuperSeguraParaTestsUnitarios2026!",
            Issuer = "OsmiozRetoEventos.Api",
            Audience = "OsmiozRetoEventos.Clients",
            ExpirationMinutes = 60
        });

        var generator = new JwtTokenGenerator(settings);
        var usuario = new Usuario
        {
            Id = 15,
            NombreCompleto = "Lucía Vendedora",
            Email = "vendedor2@eventos.com",
            Rol = Roles.Vendedor,
            Activo = true
        };

        var (token, expirationUtc) = generator.GenerateToken(usuario);

        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.True(expirationUtc > DateTime.UtcNow);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("15", jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal(Roles.Vendedor, jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal("vendedor2@eventos.com", jwt.Claims.First(c => c.Type == ClaimTypes.Email).Value);
    }
}
