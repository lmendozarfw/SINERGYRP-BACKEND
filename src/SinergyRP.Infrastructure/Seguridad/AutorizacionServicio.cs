using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Decoradores.Seguridad;
using SinergyRP.Infrastructure.Persistencia;

public class AutorizacionServicio(ApplicationDbContext context, IUsuarioActual usuarioActual) : IAutorizacionServicio
{
    public async Task<bool> TienePermisosAsync(IEnumerable<string> permisos, CancellationToken ct)
    {
        var idUsuario = usuarioActual.IdUsuario;
        var idOrganizacion = usuarioActual.IdOrganizacion;
        // otnener el usuario de la organizacion
        var usuarioOrganizacion = await context.OrganizacionesUsuario.FirstOrDefaultAsync(uo => uo.UsuarioId == idUsuario && uo.OrganizacionId == idOrganizacion, ct);
        if (usuarioOrganizacion == null)
        {
            throw new UnauthorizedAccessException("El usuario no pertenece a la organización especificada.");
        }
        var permisosRequeridos = permisos
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Distinct()
            .ToList();

        if (permisosRequeridos.Count == 0)
        {
            return true;
        }

        var codigosConcedidos = await context.OrganizacionesUsuario.AsQueryable().AsNoTracking()
            .Where(uo => uo.Id == usuarioOrganizacion.Id)
            .Select(uo => new
            {
                Concedidos = uo.Roles
                    .SelectMany(r => r.Rol.Permisos.Select(rp => rp.Permiso.Codigo))
                    .Concat(uo.Permisos.Where(p => p.Concedido).Select(p => p.Permiso.Codigo)),
                Denegados = uo.Permisos.Where(p => !p.Concedido).Select(p => p.Permiso.Codigo)
            })
            .SelectMany(x => x.Concedidos.Except(x.Denegados))
            .Distinct()
            .ToListAsync(ct);

        return permisosRequeridos.All(p => codigosConcedidos.Contains(p));
    }
}