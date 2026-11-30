using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioPagoProveedor(ApplicationDbContext db) : RepositorioBase<PagoProveedor>(db), IPagoProveedorRepositorio
{
    protected override DbSet<PagoProveedor> Conjunto => Db.PagosProveedor;

    public Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken) =>
        Db.PagosProveedor.AnyAsync(p => p.OrganizacionId == organizacionId && p.Folio == folio, cancellationToken);
}
