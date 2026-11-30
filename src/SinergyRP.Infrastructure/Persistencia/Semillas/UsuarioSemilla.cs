using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SinergyRP.Application.Seguridad;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Semillas;

public class UsuarioSemilla(
    ApplicationDbContext context,
    IOptions<OpcionesSemilla> opciones,
    IHasheadorDeContrasenas hasheador
    ) : ISemilla
{
    
    public string CODIGO_ORGANIZACION = "DEMO";
    public async Task SembrarAsync(CancellationToken ct)
    {
        var opcion = opciones.Value;
        var organizacion = await context.Organizaciones.FirstOrDefaultAsync(o => o.Codigo == CODIGO_ORGANIZACION, ct);
        if (organizacion is null)
        {
            throw new Exception($"El seeder de organizacion no se ha ejecutado correctamente.");
        }
        var usuario = await context.Usuarios
            .FirstOrDefaultAsync(x => x.Codigo == opcion.UsuarioCodigo, ct);
        if (usuario is null)
        {
            usuario = new Usuario(
                opcion.UsuarioCodigo,
                opcion.UsuarioNombre,
                hasheador.GenerarHash(opcion.UsuarioContrasena),
                null);
            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync(ct);
        }

        var membresia = await context.OrganizacionesUsuario
            .FirstOrDefaultAsync(x => x.UsuarioId == usuario.Id && x.OrganizacionId == organizacion.Id, ct);
        if (membresia is null)
        {
            membresia = new UsuarioOrganizacion(organizacion.Id, usuario.Id);
            context.OrganizacionesUsuario.Add(membresia);
            await context.SaveChangesAsync(ct);
        }

        foreach (var codigoRol in opcion.Roles
                     .Where(x => !string.IsNullOrWhiteSpace(x))
                     .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var rol = await context.Roles.FirstOrDefaultAsync(x => x.Codigo == codigoRol, ct)
                      ?? new Rol(codigoRol, codigoRol, null, null);
            if (context.Entry(rol).State == EntityState.Detached)
            {
                context.Roles.Add(rol);
                await context.SaveChangesAsync(ct);
            }

            var asignado = await context.RolesUsuarioOrganizacion.AnyAsync(
                x => x.UsuarioOrganizacionId == membresia.Id && x.RolId == rol.Id, ct);
            if (!asignado)
                context.RolesUsuarioOrganizacion.Add(new UsuarioOrganizacionRol(membresia.Id, rol.Id));
        }

        await context.SaveChangesAsync(ct);
    }
}