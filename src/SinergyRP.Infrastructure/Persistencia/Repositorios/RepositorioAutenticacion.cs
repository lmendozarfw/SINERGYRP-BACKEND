using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Autenticacion;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios;

public sealed class RepositorioAutenticacion(ApplicationDbContext db) : IRepositorioAutenticacion
{
    public Task<Usuario?> ObtenerUsuarioPorCodigoAsync(string codigo, CancellationToken ct) =>
        db.Usuarios.FirstOrDefaultAsync(u => u.Codigo == codigo, ct);

    public Task<Usuario?> ObtenerUsuarioPorIdAsync(int id, CancellationToken ct) =>
        db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<IReadOnlyList<MembresiaOrganizacion>> ObtenerMembresiasAsync(int usuarioId, CancellationToken ct)
    {
        var datos = await db.OrganizacionesUsuario.AsNoTracking()
            .Where(x => x.UsuarioId == usuarioId
                        && x.Organizacion.Activo && x.Organizacion.FechaEliminacion == null)
            .Select(x => new
            {
                x.OrganizacionId,
                x.Organizacion.Codigo,
                Roles = x.Roles
                    .Where(r => r.Rol.Activo && r.Rol.FechaEliminacion == null)
                    .Select(r => r.Rol.Codigo).ToList()
            })
            .ToListAsync(ct);

        return datos.Select(d => new MembresiaOrganizacion(d.OrganizacionId, d.Codigo, d.Roles)).ToList();
    }

    public Task<TokenRenovacion?> ObtenerTokenPorHashAsync(string hash, CancellationToken ct) =>
        db.TokensRenovacion.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

    public void AgregarToken(TokenRenovacion token) => db.TokensRenovacion.Add(token);

    public Task RevocarTokensDeUsuarioAsync(int usuarioId, int? organizacionId, CancellationToken ct) =>
        db.TokensRenovacion
            .Where(t => t.UsuarioId == usuarioId
                        && (organizacionId == null || t.OrganizacionId == organizacionId)
                        && t.FechaRevocacion == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.FechaRevocacion, DateTime.UtcNow), ct);
}