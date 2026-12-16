using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios.Seguridad;

public sealed class SesionRepositorio(ApplicationDbContext context) : ISesionRepositorio
{
    public async Task AgregarAsync(Sesion sesion, CancellationToken cancellationToken)
    {
        await context.Sesiones.AddAsync(sesion, cancellationToken);
    }

    public Task<Sesion?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.Sesiones.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public Task<Sesion?> ObtenerPorTokenRenovacionHashAsync(string tokenRenovacionHash, CancellationToken cancellationToken = default)
    {
        return context.Sesiones.FirstOrDefaultAsync(s => s.TokenRenovacionHash == tokenRenovacionHash, cancellationToken);
    }

    public async Task<IReadOnlyList<Sesion>> ObtenerActivasPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var ahora = DateTime.UtcNow;
        return await context.Sesiones
            .AsNoTracking()
            .Where(s => s.IdUsuario == idUsuario && s.FechaRevocacion == null && s.FechaExpiracion > ahora)
            .OrderByDescending(s => s.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public Task ActualizarAsync(Sesion sesion, CancellationToken cancellationToken)
    {
        context.Sesiones.Update(sesion);
        return Task.CompletedTask;
    }

    public Task EliminarAsync(Sesion sesion, CancellationToken cancellationToken)
    {
        context.Sesiones.Remove(sesion);
        return Task.CompletedTask;
    }

    public async Task RevocarSesionesPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var ahora = DateTime.UtcNow;
        await context.Sesiones
            .Where(s => s.IdUsuario == idUsuario && s.FechaRevocacion == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.FechaRevocacion, ahora), cancellationToken);
    }

    public async Task RevocarTodasAsync(int? idUsuario, CancellationToken cancellationToken = default)
    {
        var ahora = DateTime.UtcNow;
        var consulta = context.Sesiones.AsNoTracking();
        if (idUsuario != null)
        {
            consulta = consulta.Where(s => s.IdUsuario != idUsuario);
        }
        await consulta.ExecuteUpdateAsync(s => s.SetProperty(x => x.FechaRevocacion, ahora));
    }
}
