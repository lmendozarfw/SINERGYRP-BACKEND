using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioRecepcionCompra(ApplicationDbContext db) : RepositorioBase<RecepcionCompra>(db), IRecepcionCompraRepositorio
{
    protected override DbSet<RecepcionCompra> Conjunto => Db.RecepcionesCompra;

    public Task<bool> ExistePorFolioAsync(int ordenCompraId, string folio, CancellationToken cancellationToken) =>
        Db.RecepcionesCompra.AnyAsync(r => r.OrdenCompraId == ordenCompraId && r.Folio == folio, cancellationToken);

    public Task<RecepcionCompra?> ObtenerConPartidasAsync(int id, CancellationToken cancellationToken) =>
        Db.RecepcionesCompra
            .Include(r => r.Partidas).ThenInclude(p => p.OrdenCompraPartida)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
}
