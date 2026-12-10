using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioProveedor(ApplicationDbContext db) : RepositorioBase<Proveedor>(db), IProveedorRepositorio
{
    protected override DbSet<Proveedor> Conjunto => Db.Proveedores;

    public void EliminarUnidadNegocio(ProveedorUnidadNegocio vinculo) => Db.Set<ProveedorUnidadNegocio>().Remove(vinculo);

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken) =>
        Db.Proveedores.AnyAsync(p => p.OrganizacionId == organizacionId && p.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int excluirId, CancellationToken cancellationToken) =>
        Db.Proveedores.AnyAsync(
            p => p.OrganizacionId == organizacionId && p.Codigo == codigo && p.Id != excluirId,
            cancellationToken);

    public Task<Proveedor?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.Proveedores.FirstOrDefaultAsync(
            p => p.Id == id && p.OrganizacionId == organizacionId && p.FechaEliminacion == null,
            cancellationToken);

    public Task<Proveedor?> ObtenerDetalleAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.Proveedores
            .Include(p => p.Contactos)
            .Include(p => p.Domicilios)
            .Include(p => p.CuentasBancarias)
            .Include(p => p.UnidadesNegocio)
            .FirstOrDefaultAsync(p => p.Id == id && p.OrganizacionId == organizacionId && p.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteRegimenFiscalAsync(int regimenFiscalId, CancellationToken cancellationToken) =>
        Db.RegimenesFiscales.AnyAsync(r => r.Id == regimenFiscalId && r.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteMonedaAsync(int organizacionId, int monedaId, CancellationToken cancellationToken) =>
        Db.Monedas.AnyAsync(m => m.Id == monedaId && m.IdOrganizacion == organizacionId && m.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteFormaPagoSatAsync(int formaPagoSatId, CancellationToken cancellationToken) =>
        Db.FormasPagoSat.AnyAsync(f => f.Id == formaPagoSatId && f.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteMetodoPagoSatAsync(int metodoPagoSatId, CancellationToken cancellationToken) =>
        Db.MetodosPagoSat.AnyAsync(m => m.Id == metodoPagoSatId && m.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteMunicipioAsync(int municipioId, CancellationToken cancellationToken) =>
        Db.Municipios.AnyAsync(m => m.Id == municipioId, cancellationToken);

    public Task<bool> ExisteUnidadNegocioAsync(int organizacionId, int unidadNegocioId, CancellationToken cancellationToken) =>
        Db.UnidadesNegocio.AnyAsync(
            u => u.Id == unidadNegocioId && u.IdOrganizacion == organizacionId && u.FechaEliminacion == null,
            cancellationToken);

    public async Task<IReadOnlyList<Proveedor>> ListarAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.Proveedores.AsNoTracking()
            .Where(p => p.OrganizacionId == organizacionId && p.Activo && p.FechaEliminacion == null)
            .OrderBy(p => p.RazonSocial)
            .ToListAsync(cancellationToken);
}
