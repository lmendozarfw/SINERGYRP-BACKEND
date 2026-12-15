using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class MunicipioRepositorio(ApplicationDbContext db)
    : RepositorioBase<Municipio>(db), IMunicipioRepositorio
{
    protected override DbSet<Municipio> Conjunto => Db.Municipios;

    public Task<bool> ExistePorCodigoAsync(int idEstado, string codigo, CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(m => m.IdEstado == idEstado && m.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(int idEstado, string codigo, int idExcluir, CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(m => m.IdEstado == idEstado && m.Codigo == codigo && m.Id != idExcluir, cancellationToken);

    public Task<IResultadoPaginado<Municipio>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(Conjunto.AsNoTracking().OrderBy(m => m.Nombre), paginacion, cancellationToken);

    public async Task<ICollection<Municipio>> ObtenerParaSelectorAsync(
        int? estadoId,
        CancellationToken cancellationToken)
    {
        var consulta = Conjunto.AsNoTracking();
        if (estadoId is not null)
        {
            consulta = consulta.Where(m => m.IdEstado == estadoId);
        }

        return await consulta.ToListAsync(cancellationToken);
    }
}
