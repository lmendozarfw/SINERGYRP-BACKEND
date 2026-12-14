using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioClasificacionCliente(ApplicationDbContext db)
    : RepositorioBase<ClasificacionCliente>(db), IClasificacionClienteRepositorio
{
    protected override DbSet<ClasificacionCliente> Conjunto => Db.ClasificacionesCliente;

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int? excluirId, CancellationToken cancellationToken) =>
        Db.ClasificacionesCliente.AnyAsync(
            c => c.OrganizacionId == organizacionId && c.Codigo == codigo && (excluirId == null || c.Id != excluirId),
            cancellationToken);

    public Task<ClasificacionCliente?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.ClasificacionesCliente.FirstOrDefaultAsync(
            c => c.Id == id && c.OrganizacionId == organizacionId && c.FechaEliminacion == null,
            cancellationToken);

    public async Task<IReadOnlyList<ClasificacionCliente>> ListarAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.ClasificacionesCliente.AsNoTracking()
            .Where(c => c.OrganizacionId == organizacionId && c.FechaEliminacion == null)
            .OrderBy(c => c.Codigo)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ClasificacionCliente>> ListarActivasAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.ClasificacionesCliente.AsNoTracking()
            .Where(c => c.OrganizacionId == organizacionId && c.Activo && c.FechaEliminacion == null)
            .OrderBy(c => c.Codigo)
            .ToListAsync(cancellationToken);
}
