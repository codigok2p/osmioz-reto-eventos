using OsmiozRetoEventos.Domain.Entities;

namespace OsmiozRetoEventos.Application.Interfaces.Security;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpirationUtc) GenerateToken(Usuario usuario);
}
