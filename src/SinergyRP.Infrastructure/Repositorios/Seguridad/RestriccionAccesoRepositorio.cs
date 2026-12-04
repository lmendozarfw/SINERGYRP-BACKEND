using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Domain.Enumeraciones.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace SinergyRP.Infrastructure.Repositorios.Seguridad;

public sealed class RestriccionAccesoRepositorio(ApplicationDbContext context) : IRestriccionAccesoRepositorio
{
    public Task ActualizarAsync(RestriccionAcceso entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task AgregarAsync(RestriccionAcceso entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task EliminarAsync(RestriccionAcceso entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> EsUsuarioExcepcion(int idRestriccionAcceso, int idUsuario, CancellationToken cancellationToken = default)
    {
        var excepcion = await context.ExcepcionesRestriccionAcceso.Where(e => e.RestriccionAccesoId == idRestriccionAcceso && e.UsuarioId == idUsuario).FirstOrDefaultAsync();
        return excepcion != null;
    }

    public async Task<bool> EsUsuarioRestringido(int idRestriccionAcceso, int idUsuario, CancellationToken cancellationToken = default)
    {
        var restriccion = await context.RestriccionesAccesoUsuarios.Where(rau => rau.RestriccionAccesoId == idRestriccionAcceso && rau.UsuarioId == idUsuario).FirstOrDefaultAsync();
        return restriccion != null;
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IResultadoPaginado<RestriccionAcceso>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RestriccionAcceso?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<RestriccionAcceso?> ObtenerRestriccionActivaAhora(int idOrganizacion, CancellationToken cancellationToken = default)
    {
        var hoy = DateTime.UtcNow;
        return await context.RestriccionesAcceso
            .Where(
                r => r.Estado == EstadoRestriccionAcceso.ACTIVO 
                && r.Inicio >= hoy && hoy <= r.Fin
                && r.IdOrganizacion == idOrganizacion
                )
            .FirstOrDefaultAsync();
    }
}
