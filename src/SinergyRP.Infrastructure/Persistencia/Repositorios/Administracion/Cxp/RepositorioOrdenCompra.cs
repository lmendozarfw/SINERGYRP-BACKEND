using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioOrdenCompra(ApplicationDbContext db) : RepositorioBase<OrdenCompra>(db), IOrdenCompraRepositorio
{
    protected override DbSet<OrdenCompra> Conjunto => Db.OrdenesCompra;

    public Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken) =>
        Db.OrdenesCompra.AnyAsync(o => o.OrganizacionId == organizacionId && o.Folio == folio, cancellationToken);

    public Task<OrdenCompra?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.OrdenesCompra.Include(o => o.Partidas)
            .FirstOrDefaultAsync(o => o.Id == id && o.OrganizacionId == organizacionId, cancellationToken);
}
