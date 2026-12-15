using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class UnidadNegocioRepositorio(ApplicationDbContext db)
    : RepositorioBase<UnidadNegocio>(db), IUnidadNegocioRepositorio
{
    protected override DbSet<UnidadNegocio> Conjunto => Db.UnidadesNegocio;
    protected override IQueryable<UnidadNegocio> Consulta =>
        Conjunto.Where(u => u.FechaEliminacion == null);

    public Task<bool> ExistePorCodigoAsync(
        int organizacionId,
        string codigo,
        CancellationToken cancellationToken) =>
        Consulta.AnyAsync(
            u => u.IdOrganizacion == organizacionId && u.Codigo == codigo,
            cancellationToken);

    public Task<bool> ExistePorCodigoAsync(
        int organizacionId,
        string codigo,
        int idExcluir,
        CancellationToken cancellationToken) =>
        Consulta.AnyAsync(
            u => u.IdOrganizacion == organizacionId && u.Codigo == codigo && u.Id != idExcluir,
            cancellationToken);

    public Task<UnidadNegocio?> ObtenerPorIdAsync(
        int id,
        int organizacionId,
        CancellationToken cancellationToken) =>
        Consulta.FirstOrDefaultAsync(
            u => u.Id == id && u.IdOrganizacion == organizacionId,
            cancellationToken);

    public Task<IResultadoPaginado<UnidadNegocio>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(
            Consulta.AsNoTracking()
                .Where(u => u.IdOrganizacion == contexto.OrganizacionId)
                .OrderBy(u => u.Nombre),
            paginacion,
            cancellationToken);

    public async Task<ICollection<UnidadNegocio>> ObtenerParaSelectorAsync(
        int idOrganizacion,
        CancellationToken cancellationToken) =>
        await Conjunto.AsNoTracking()
            .Where(u => u.IdOrganizacion == idOrganizacion)
            .ToListAsync(cancellationToken);
}
