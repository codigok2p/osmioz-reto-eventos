using Microsoft.EntityFrameworkCore;
using OsmiozRetoEventos.Application.Interfaces.Repositories;
using OsmiozRetoEventos.Domain.Entities;
using OsmiozRetoEventos.Infrastructure.Persistence;

namespace OsmiozRetoEventos.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly RetoEventosDbContext _dbContext;

    public UsuarioRepository(RetoEventosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Usuario?> ObtenerPorEmailAsync(string email, CancellationToken ct = default)
    {
        return await _dbContext.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower(), ct);
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _dbContext.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, ct);
    }
}
