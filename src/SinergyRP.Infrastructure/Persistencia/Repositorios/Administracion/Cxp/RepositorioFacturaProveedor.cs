using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioFacturaProveedor(ApplicationDbContext db) : RepositorioBase<FacturaProveedor>(db), IFacturaProveedorRepositorio
{
    protected override DbSet<FacturaProveedor> Conjunto => Db.FacturasProveedor;

    public Task<bool> ExistePorUuidAsync(int organizacionId, string uuid, CancellationToken cancellationToken) =>
        Db.FacturasProveedor.AnyAsync(f => f.OrganizacionId == organizacionId && f.Uuid == uuid, cancellationToken);

    public Task<FacturaProveedor?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.FacturasProveedor.FirstOrDefaultAsync(f => f.Id == id && f.OrganizacionId == organizacionId, cancellationToken);

    public async Task<IReadOnlyList<FacturaProveedor>> ListarAsync(int organizacionId, int? proveedorId, bool soloConSaldo, CancellationToken cancellationToken) =>
        await Db.FacturasProveedor.AsNoTracking()
            .Where(f => f.OrganizacionId == organizacionId
                        && (proveedorId == null || f.ProveedorId == proveedorId)
                        && (!soloConSaldo || f.SaldoPendiente > 0))
            .OrderBy(f => f.FechaFactura)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<FacturaProveedor>> ListarParaAntiguedadAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.FacturasProveedor.AsNoTracking()
            .Include(f => f.Proveedor)
            .Where(f => f.OrganizacionId == organizacionId
                        && f.SaldoPendiente > 0
                        && f.Estado != EstadoFacturaProveedor.Rechazada
                        && f.Estado != EstadoFacturaProveedor.Cancelada)
            .OrderBy(f => f.FechaFactura)
            .ToListAsync(cancellationToken);
}
