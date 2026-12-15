using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class EstadoRepositorio(ApplicationDbContext db)
    : RepositorioBase<Estado>(db), IEstadoRepositorio
{
    protected override DbSet<Estado> Conjunto => Db.Estados;

    public Task<bool> ExistePorCodigoAsync(int idPais, string codigo, CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(e => e.IdPais == idPais && e.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(int idPais, string codigo, int idExcluir, CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(e => e.IdPais == idPais && e.Codigo == codigo && e.Id != idExcluir, cancellationToken);

    public Task<IResultadoPaginado<Estado>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(Conjunto.AsNoTracking().OrderBy(e => e.Nombre), paginacion, cancellationToken);

    public async Task<ICollection<Estado>> ObtenerParaSelectorAsync(
        int? paisId,
        CancellationToken cancellationToken)
    {
        var consulta = Conjunto.AsNoTracking();
        if (paisId is not null)
        {
            consulta = consulta.Where(e => e.IdPais == paisId);
        }

        return await consulta.ToListAsync(cancellationToken);
    }
}
