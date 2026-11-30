using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioProgramacionCobro(ApplicationDbContext db) : RepositorioBase<ProgramacionCobro>(db), IProgramacionCobroRepositorio
{
    protected override DbSet<ProgramacionCobro> Conjunto => Db.ProgramacionesCobro;

    public Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken) =>
        Db.ProgramacionesCobro.AnyAsync(p => p.OrganizacionId == organizacionId && p.Folio == folio, cancellationToken);

    public Task<ProgramacionCobro?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.ProgramacionesCobro.FirstOrDefaultAsync(p => p.Id == id && p.OrganizacionId == organizacionId, cancellationToken);
}
