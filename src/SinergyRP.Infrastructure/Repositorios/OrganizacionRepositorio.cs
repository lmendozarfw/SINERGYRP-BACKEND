using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class OrganizacionRepositorio(ApplicationDbContext context) : IOrganizacionRepositorio
{
    public Task ActualizarAsync(Organizacion entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task AgregarAsync(Organizacion entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task EliminarAsync(Organizacion entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        var organizacion = await context.Organizaciones.Where(o => o.Id == id).FirstOrDefaultAsync();
        return organizacion != null;
    }

    public Task<IResultadoPaginado<Organizacion>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<ICollection<Organizacion>> ObtenerParaSelectorAsync(CancellationToken cancellationToken)
    {
        return await context.Organizaciones
        .AsNoTracking()
        .ToListAsync(cancellationToken);
    }

    public Task<Organizacion?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<ICollection<Organizacion>> ObtenerPorUsuario(int idUsuario, CancellationToken cancellationToken)
    {
        return await context.OrganizacionesUsuario
        .Include(ou => ou.Organizacion)
        .Where(ou => ou.UsuarioId == idUsuario)
        .Select(ou => ou.Organizacion)
        .ToListAsync(cancellationToken);
    }
}