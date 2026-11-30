using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioProveedor(ApplicationDbContext db) : RepositorioBase<Proveedor>(db), IProveedorRepositorio
{
    protected override DbSet<Proveedor> Conjunto => Db.Proveedores;

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken) =>
        Db.Proveedores.AnyAsync(p => p.OrganizacionId == organizacionId && p.Codigo == codigo, cancellationToken);

    public Task<Proveedor?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.Proveedores.FirstOrDefaultAsync(
            p => p.Id == id && p.OrganizacionId == organizacionId && p.FechaEliminacion == null,
            cancellationToken);

    public async Task<IReadOnlyList<Proveedor>> ListarAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.Proveedores.AsNoTracking()
            .Where(p => p.OrganizacionId == organizacionId && p.Activo && p.FechaEliminacion == null)
            .OrderBy(p => p.RazonSocial)
            .ToListAsync(cancellationToken);
}
