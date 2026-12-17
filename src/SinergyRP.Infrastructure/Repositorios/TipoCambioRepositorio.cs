using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class TipoCambioRepositorio(ApplicationDbContext db)
    : RepositorioBase<TipoCambio>(db), ITipoCambioRepositorio
{
    protected override DbSet<TipoCambio> Conjunto => Db.TiposCambio;

    public override Task<TipoCambio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        Conjunto
            .Include(tc => tc.MonedaOrigen)
            .Include(tc => tc.MonedaDestino)
            .FirstOrDefaultAsync(tc => tc.Id == id, cancellationToken);

    public Task<bool> ExistePorMonedaIdOrigenIdDestino(
        int idOrigen,
        int idDestino,
        DateOnly fecha,
        CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(
            tc => tc.IdMonedaOrigen == idOrigen
                  && tc.IdMonedaDestino == idDestino
                  && tc.Fecha == fecha,
            cancellationToken);

    public Task<IResultadoPaginado<TipoCambio>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(
            Conjunto.AsNoTracking()
                .Include(tc => tc.MonedaOrigen)
                .Include(tc => tc.MonedaDestino)
                .OrderByDescending(tc => tc.Fecha)
                .ThenBy(tc => tc.MonedaOrigen.Codigo)
                .ThenBy(tc => tc.MonedaDestino.Codigo),
            paginacion,
            cancellationToken);

    public async Task<ICollection<TipoCambio>> ObtenerParaSelectorAsync(CancellationToken cancellationToken) =>
        await Conjunto.AsNoTracking()
            .Include(tc => tc.MonedaOrigen)
            .Include(tc => tc.MonedaDestino)
            .ToListAsync(cancellationToken);

    public Task<TipoCambio?> ObtenerUltimoPorMonedasAsync(int idMonedaOrigen, int idMonedaDestino, CancellationToken cancellationToken) =>
        Conjunto.AsNoTracking()
            .Where(tc => tc.IdMonedaOrigen == idMonedaOrigen && tc.IdMonedaDestino == idMonedaDestino)
            .OrderByDescending(tc => tc.Fecha)
            .ThenByDescending(tc => tc.Id)
            .FirstOrDefaultAsync(cancellationToken);
}
