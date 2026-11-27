using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios;

public sealed class RepositorioCxp(ApplicationDbContext db) : IRepositorioCxp
{
    public Task<bool> ExisteCodigoProveedorAsync(int organizacionId, string codigo, CancellationToken ct) =>
        db.Proveedores.AnyAsync(p => p.OrganizacionId == organizacionId && p.Codigo == codigo, ct);

    public void Agregar(Proveedor proveedor) => db.Proveedores.Add(proveedor);

    public Task<Proveedor?> ObtenerProveedorAsync(int organizacionId, int id, CancellationToken ct) =>
        db.Proveedores.FirstOrDefaultAsync(p => p.Id == id && p.OrganizacionId == organizacionId && p.FechaEliminacion == null, ct);

    public async Task<IReadOnlyList<Proveedor>> ListarProveedoresAsync(int organizacionId, CancellationToken ct) =>
        await db.Proveedores.AsNoTracking()
            .Where(p => p.OrganizacionId == organizacionId && p.Activo && p.FechaEliminacion == null)
            .OrderBy(p => p.RazonSocial)
            .ToListAsync(ct);

    public void Agregar(PagoRecurrente pago) => db.PagosRecurrentes.Add(pago);

    public async Task<IReadOnlyList<PagoRecurrente>> ListarPagosRecurrentesAsync(int organizacionId, CancellationToken ct) =>
        await db.PagosRecurrentes.AsNoTracking()
            .Where(p => p.OrganizacionId == organizacionId && p.Activo && p.FechaEliminacion == null)
            .OrderBy(p => p.Concepto)
            .ToListAsync(ct);

    public Task<bool> ExisteFolioOrdenAsync(int organizacionId, string folio, CancellationToken ct) =>
        db.OrdenesCompra.AnyAsync(o => o.OrganizacionId == organizacionId && o.Folio == folio, ct);

    public void Agregar(OrdenCompra orden) => db.OrdenesCompra.Add(orden);

    public Task<OrdenCompra?> ObtenerOrdenAsync(int organizacionId, int id, CancellationToken ct) =>
        db.OrdenesCompra.Include(o => o.Partidas)
            .FirstOrDefaultAsync(o => o.Id == id && o.OrganizacionId == organizacionId, ct);

    public Task<bool> ExisteFolioRecepcionAsync(int ordenCompraId, string folio, CancellationToken ct) =>
        db.RecepcionesCompra.AnyAsync(r => r.OrdenCompraId == ordenCompraId && r.Folio == folio, ct);

    public void Agregar(RecepcionCompra recepcion) => db.RecepcionesCompra.Add(recepcion);

    public Task<RecepcionCompra?> ObtenerRecepcionAsync(int id, CancellationToken ct) =>
        db.RecepcionesCompra
            .Include(r => r.Partidas).ThenInclude(p => p.OrdenCompraPartida)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<bool> ExisteUuidFacturaAsync(int organizacionId, string uuid, CancellationToken ct) =>
        db.FacturasProveedor.AnyAsync(f => f.OrganizacionId == organizacionId && f.Uuid == uuid, ct);

    public void Agregar(FacturaProveedor factura) => db.FacturasProveedor.Add(factura);

    public Task<FacturaProveedor?> ObtenerFacturaAsync(int organizacionId, int id, CancellationToken ct) =>
        db.FacturasProveedor.FirstOrDefaultAsync(f => f.Id == id && f.OrganizacionId == organizacionId, ct);

    public async Task<IReadOnlyList<FacturaProveedor>> ListarFacturasAsync(int organizacionId, int? proveedorId, bool soloConSaldo, CancellationToken ct) =>
        await db.FacturasProveedor.AsNoTracking()
            .Where(f => f.OrganizacionId == organizacionId
                        && (proveedorId == null || f.ProveedorId == proveedorId)
                        && (!soloConSaldo || f.SaldoPendiente > 0))
            .OrderBy(f => f.FechaFactura)
            .ToListAsync(ct);

    public Task<bool> ExisteFolioProgramacionAsync(int organizacionId, string folio, CancellationToken ct) =>
        db.ProgramacionesPago.AnyAsync(p => p.OrganizacionId == organizacionId && p.Folio == folio, ct);

    public void Agregar(ProgramacionPago programacion) => db.ProgramacionesPago.Add(programacion);

    public Task<ProgramacionPago?> ObtenerProgramacionAsync(int organizacionId, int id, CancellationToken ct) =>
        db.ProgramacionesPago.FirstOrDefaultAsync(p => p.Id == id && p.OrganizacionId == organizacionId, ct);

    public Task<bool> ExisteFolioPagoAsync(int organizacionId, string folio, CancellationToken ct) =>
        db.PagosProveedor.AnyAsync(p => p.OrganizacionId == organizacionId && p.Folio == folio, ct);

    public void Agregar(PagoProveedor pago) => db.PagosProveedor.Add(pago);

    public async Task<IReadOnlyList<FacturaProveedor>> FacturasParaAntiguedadAsync(int organizacionId, CancellationToken ct) =>
        await db.FacturasProveedor.AsNoTracking()
            .Include(f => f.Proveedor)
            .Where(f => f.OrganizacionId == organizacionId
                        && f.SaldoPendiente > 0
                        && f.Estado != EstadoFacturaProveedor.Rechazada
                        && f.Estado != EstadoFacturaProveedor.Cancelada)
            .OrderBy(f => f.FechaFactura)
            .ToListAsync(ct);
}
