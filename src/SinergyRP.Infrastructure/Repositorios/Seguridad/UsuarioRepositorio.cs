using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios.Seguridad;

public sealed class UsuarioRepositorio(ApplicationDbContext context) : IUsuarioRepositorio
{
    public Task ActualizarAsync(Usuario entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task AgregarAsync(Usuario entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task EliminarAsync(Usuario entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IResultadoPaginado<Usuario>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<ICollection<string>> ObtenerCodigosPermisos(int idOrganizacion, int idUsuario, CancellationToken cancellationToken)
    {
        var usuarioOrganizacion = await context.OrganizacionesUsuario.FirstOrDefaultAsync(uo => uo.UsuarioId == idUsuario && uo.OrganizacionId == idOrganizacion, cancellationToken);
        return await context.OrganizacionesUsuario.AsQueryable().AsNoTracking()
            .Where(uo => uo.Id == usuarioOrganizacion!.Id)
            .Select(uo => new
            {
                Concedidos = uo.Roles
                    .SelectMany(r => r.Rol.Permisos.Select(rp => rp.Permiso.Codigo))
                    .Concat(uo.Permisos.Where(p => p.Concedido).Select(p => p.Permiso.Codigo)),
                Denegados = uo.Permisos.Where(p => !p.Concedido).Select(p => p.Permiso.Codigo)
            })
            .SelectMany(x => x.Concedidos.Except(x.Denegados))
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<ICollection<string>> ObtenerCodigosRoles(int idOrganizacion, int idUsuario, CancellationToken cancellationToken)
    {
        return await context.OrganizacionesUsuario.AsQueryable().AsNoTracking()
            .Where(uo => uo.UsuarioId == idUsuario && uo.OrganizacionId == idOrganizacion)
            .SelectMany(uo => uo.Roles.Select(r => r.Rol.Codigo))
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<Usuario?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken)
    {
        return await context.Usuarios.Where(u => u.Codigo == codigo).FirstOrDefaultAsync();
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Usuarios.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<bool> PerteneceAOrganizacion(int idOrganizacion, int idUsuario, CancellationToken cancellationToken)
    {
        var membresia = await context.OrganizacionesUsuario.Where(ou => ou.OrganizacionId == idOrganizacion && ou.UsuarioId == idUsuario).FirstOrDefaultAsync();
        return membresia != null;
    }


}
