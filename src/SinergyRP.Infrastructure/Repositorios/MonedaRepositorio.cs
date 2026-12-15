using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class MonedaRepositorio(ApplicationDbContext db)
    : RepositorioBase<Moneda>(db), IMonedaRepositorio
{
    protected override DbSet<Moneda> Conjunto => Db.Monedas;
    protected override IQueryable<Moneda> Consulta =>
        Conjunto.Where(m => m.FechaEliminacion == null);

    public Task<bool> ExistePorCodigoAsync(string codigo, CancellationToken cancellationToken) =>
        Consulta.AnyAsync(m => m.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(string codigo, int idExcluir, CancellationToken cancellationToken) =>
        Consulta.AnyAsync(m => m.Codigo == codigo && m.Id != idExcluir, cancellationToken);

    public Task<Moneda?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken) =>
        Consulta.FirstOrDefaultAsync(m => m.Codigo == codigo, cancellationToken);

    public Task<IResultadoPaginado<Moneda>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(Consulta.AsNoTracking().OrderBy(m => m.Codigo), paginacion, cancellationToken);

    public async Task<ICollection<Moneda>> ObtenerParaSelectorAsync(CancellationToken cancellationToken)
    {
        return await Consulta.ToListAsync(cancellationToken);
    }

}
