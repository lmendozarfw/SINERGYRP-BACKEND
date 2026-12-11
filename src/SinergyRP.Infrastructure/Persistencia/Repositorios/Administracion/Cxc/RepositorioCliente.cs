using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Infrastructure.Paginacion;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioCliente(ApplicationDbContext db) : RepositorioBase<Cliente>(db), IClienteRepositorio
{
    protected override DbSet<Cliente> Conjunto => Db.Clientes;

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken) =>
        Db.Clientes.AnyAsync(c => c.OrganizacionId == organizacionId && c.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int idExcluir, CancellationToken cancellationToken) =>
        Db.Clientes.AnyAsync(
            c => c.OrganizacionId == organizacionId && c.Codigo == codigo && c.Id != idExcluir,
            cancellationToken);

    public Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, CancellationToken cancellationToken) =>
        Db.Clientes.AnyAsync(
            c => c.OrganizacionId == organizacionId && c.Rfc == rfc && c.FechaEliminacion == null,
            cancellationToken);

    public Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, int idExcluir, CancellationToken cancellationToken) =>
        Db.Clientes.AnyAsync(
            c => c.OrganizacionId == organizacionId && c.Rfc == rfc && c.Id != idExcluir && c.FechaEliminacion == null,
            cancellationToken);

    public Task<Cliente?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.Clientes.FirstOrDefaultAsync(
            c => c.Id == id && c.OrganizacionId == organizacionId && c.FechaEliminacion == null,
            cancellationToken);

    public Task<Cliente?> ObtenerAgregadoAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.Clientes
            .Include(c => c.Domicilios)
            .Include(c => c.Contactos)
            .Include(c => c.CuentasBancarias)
            .Include(c => c.RegimenFiscal)
            .Include(c => c.TipoIva)
            .Include(c => c.UsoCfdiPredeterminado)
            .Include(c => c.FormaPagoPredeterminada)
            .Include(c => c.MetodoPagoPredeterminado)
            .Include(c => c.Clasificacion)
            .FirstOrDefaultAsync(
                c => c.Id == id && c.OrganizacionId == organizacionId && c.FechaEliminacion == null,
                cancellationToken);

    public Task<Cliente?> ObtenerDetalleAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.Clientes.AsNoTracking()
            .Include(c => c.Domicilios)
            .Include(c => c.Contactos)
            .Include(c => c.CuentasBancarias)
            .Include(c => c.RegimenFiscal)
            .Include(c => c.TipoIva)
            .Include(c => c.UsoCfdiPredeterminado)
            .Include(c => c.FormaPagoPredeterminada)
            .Include(c => c.MetodoPagoPredeterminado)
            .Include(c => c.Clasificacion)
            .FirstOrDefaultAsync(
                c => c.Id == id && c.OrganizacionId == organizacionId && c.FechaEliminacion == null,
                cancellationToken);

    public async Task<IResultadoPaginado<Cliente>> ListarAsync(
        int organizacionId,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        await Db.Clientes.AsNoTracking()
            .Include(c => c.Clasificacion)
            .Where(c => c.OrganizacionId == organizacionId && c.Activo && c.FechaEliminacion == null)
            .OrderBy(c => c.RazonSocial)
            .ThenBy(c => c.Id)
            .Paginar(paginacion, cancellationToken);

    public Task<bool> ExisteConClasificacionAsync(int organizacionId, int clasificacionClienteId, CancellationToken cancellationToken) =>
        Db.Clientes.AnyAsync(
            c => c.OrganizacionId == organizacionId && c.ClasificacionClienteId == clasificacionClienteId && c.FechaEliminacion == null,
            cancellationToken);
}
