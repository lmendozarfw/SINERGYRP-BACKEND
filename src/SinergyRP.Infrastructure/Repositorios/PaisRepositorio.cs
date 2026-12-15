using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class PaisRepositorio(ApplicationDbContext db)
    : RepositorioBase<Pais>(db), IPaisRepositorio
{
    protected override DbSet<Pais> Conjunto => Db.Paises;

    public Task<bool> ExistePorCodigoAsync(string codigo, CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(p => p.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(string codigo, int idExcluir, CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(p => p.Codigo == codigo && p.Id != idExcluir, cancellationToken);

    public Task<IResultadoPaginado<Pais>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(Conjunto.AsNoTracking().OrderBy(p => p.Nombre), paginacion, cancellationToken);

    public async Task<ICollection<Pais>> ObtenerParaSelectorAsync(CancellationToken cancellationToken) =>
        await Conjunto.AsNoTracking().ToListAsync(cancellationToken);
}
