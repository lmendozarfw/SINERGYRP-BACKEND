using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones.Seguridad;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios.Seguridad;

public sealed class RestriccionAccesoRepositorio(ApplicationDbContext context) : IRestriccionAccesoRepositorio
{
    public Task<bool> EsUsuarioExcepcion(
        int idRestriccionAcceso,
        int idUsuario,
        CancellationToken cancellationToken = default) =>
        context.ExcepcionesRestriccionAcceso.AnyAsync(
            e => e.RestriccionAccesoId == idRestriccionAcceso && e.UsuarioId == idUsuario,
            cancellationToken);

    public Task<bool> EsUsuarioRestringido(
        int idRestriccionAcceso,
        int idUsuario,
        CancellationToken cancellationToken = default) =>
        context.RestriccionesAccesoUsuarios.AnyAsync(
            rau => rau.RestriccionAccesoId == idRestriccionAcceso && rau.UsuarioId == idUsuario,
            cancellationToken);

    public Task<RestriccionAcceso?> ObtenerRestriccionActivaAhora(
        int idOrganizacion,
        CancellationToken cancellationToken = default)
    {
        var hoy = DateTime.UtcNow;
        return context.RestriccionesAcceso.FirstOrDefaultAsync(
            r => r.Estado == EstadoRestriccionAcceso.ACTIVO
                 && r.Inicio >= hoy && hoy <= r.Fin
                 && r.IdOrganizacion == idOrganizacion,
            cancellationToken);
    }
}
