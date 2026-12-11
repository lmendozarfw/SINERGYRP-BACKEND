using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioProgramacionPago(ApplicationDbContext db) : RepositorioBase<ProgramacionPago>(db), IProgramacionPagoRepositorio
{
    protected override DbSet<ProgramacionPago> Conjunto => Db.ProgramacionesPago;

    public Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken) =>
        Db.ProgramacionesPago.AnyAsync(p => p.OrganizacionId == organizacionId && p.Folio == folio, cancellationToken);

    public Task<ProgramacionPago?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.ProgramacionesPago.FirstOrDefaultAsync(p => p.Id == id && p.OrganizacionId == organizacionId, cancellationToken);

    public Task<ProgramacionPago?> ObtenerConCuentasAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.ProgramacionesPago
            .Include(p => p.Organizacion)
            .Include(p => p.Detalles).ThenInclude(d => d.FacturaProveedor).ThenInclude(f => f.Proveedor).ThenInclude(pr => pr.CuentasBancarias)
            .FirstOrDefaultAsync(p => p.Id == id && p.OrganizacionId == organizacionId, cancellationToken);
}
