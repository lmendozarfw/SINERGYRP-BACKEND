using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public sealed class TipoIvaRepositorio(ApplicationDbContext db)
    : RepositorioBase<TipoIva>(db), ITipoIvaRepositorio
{
    protected override DbSet<TipoIva> Conjunto => Db.Set<TipoIva>();

    public async Task<bool> ExistePorCodigo(string codigo, CancellationToken cancellationToken)
    {
        var tipoIva = await Conjunto.AsNoTracking().FirstOrDefaultAsync(t => t.Codigo == codigo);
        return tipoIva != null;
    }


    public async Task<bool> ExistePorCodigoExceptoPropioAsync(int id, string codigo, CancellationToken cancellationToken)
    {
        var tipoIva = await Conjunto.AsNoTracking().FirstOrDefaultAsync(t => t.Codigo == codigo && t.Id != id, cancellationToken);
        return tipoIva != null;
    }

    public async Task<ICollection<TipoIva>> ObtenerParaSelectorAsync(CancellationToken cancellationToken)
    {
        return await Conjunto.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<IResultadoPaginado<TipoIva>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(Conjunto.AsNoTracking().OrderBy(t => t.Codigo), paginacion, cancellationToken);
}
