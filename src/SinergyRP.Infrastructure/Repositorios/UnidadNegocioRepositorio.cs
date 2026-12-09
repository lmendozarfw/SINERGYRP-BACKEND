using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class UnidadNegocioRepositorio(ApplicationDbContext contexto) : IUnidadNegocioRepositorio
{
    public void Agregar(UnidadNegocio unidadNegocio) => contexto.UnidadesNegocio.Add(unidadNegocio);

    public async Task AgregarAsync(UnidadNegocio entidad, CancellationToken cancellationToken)
    {
        await contexto.UnidadesNegocio.AddAsync(entidad, cancellationToken);
    }

    public Task ActualizarAsync(UnidadNegocio entidad, CancellationToken cancellationToken)
    {
        contexto.UnidadesNegocio.Update(entidad);
        return Task.CompletedTask;
    }

    public Task EliminarAsync(UnidadNegocio entidad, CancellationToken cancellationToken)
    {
        contexto.UnidadesNegocio.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken)
    {
        return contexto.UnidadesNegocio.AnyAsync(
            u => u.IdOrganizacion == organizacionId && u.Codigo == codigo && u.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int idExcluir, CancellationToken cancellationToken)
    {
        return contexto.UnidadesNegocio.AnyAsync(
            u => u.IdOrganizacion == organizacionId && u.Codigo == codigo && u.Id != idExcluir && u.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        return contexto.UnidadesNegocio.AnyAsync(u => u.Id == id && u.FechaEliminacion == null, cancellationToken);
    }

    public async Task<IResultadoPaginado<UnidadNegocio>> ObtenerAsync(ContextoOperacion ctx, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        var idOrganizacion = ctx.OrganizacionId;
        return await contexto.UnidadesNegocio
            .AsNoTracking()
            .Where(u => u.IdOrganizacion == idOrganizacion && u.FechaEliminacion == null)
            .OrderBy(u => u.Nombre)
            .Paginar(paginacion, cancellationToken);
    }

    public Task<UnidadNegocio?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken)
    {
        return contexto.UnidadesNegocio.FirstOrDefaultAsync(
            u => u.Id == id && u.IdOrganizacion == organizacionId && u.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<UnidadNegocio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return contexto.UnidadesNegocio.FirstOrDefaultAsync(
            u => u.Id == id && u.FechaEliminacion == null,
            cancellationToken);
    }

    public async Task<ICollection<UnidadNegocio>> ObtenerParaSelectorAsync(int idOrganizacion, CancellationToken cancellationToken)
    {
        return await contexto.UnidadesNegocio.AsNoTracking().Where(u => u.IdOrganizacion == idOrganizacion).ToListAsync(cancellationToken);
    }

}
