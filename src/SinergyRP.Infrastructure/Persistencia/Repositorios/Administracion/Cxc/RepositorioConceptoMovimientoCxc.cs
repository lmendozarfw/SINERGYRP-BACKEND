using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioConceptoMovimientoCxc(ApplicationDbContext db)
    : RepositorioBase<ConceptoMovimientoCxc>(db), IConceptoMovimientoCxcRepositorio
{
    protected override DbSet<ConceptoMovimientoCxc> Conjunto => Db.ConceptosMovimientoCxc;

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int? excluirId, CancellationToken cancellationToken) =>
        Db.ConceptosMovimientoCxc.AnyAsync(
            c => c.OrganizacionId == organizacionId
                && c.Codigo == codigo
                && c.FechaEliminacion == null
                && (excluirId == null || c.Id != excluirId),
            cancellationToken);

    public Task<ConceptoMovimientoCxc?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.ConceptosMovimientoCxc.FirstOrDefaultAsync(
            c => c.Id == id && c.OrganizacionId == organizacionId && c.FechaEliminacion == null,
            cancellationToken);

    public async Task<IReadOnlyList<ConceptoMovimientoCxc>> ListarAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.ConceptosMovimientoCxc.AsNoTracking()
            .Where(c => c.OrganizacionId == organizacionId && c.FechaEliminacion == null)
            .OrderBy(c => c.Codigo)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ConceptoMovimientoCxc>> ListarActivosAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.ConceptosMovimientoCxc.AsNoTracking()
            .Where(c => c.OrganizacionId == organizacionId && c.Activo && c.FechaEliminacion == null)
            .OrderBy(c => c.Codigo)
            .ToListAsync(cancellationToken);
}