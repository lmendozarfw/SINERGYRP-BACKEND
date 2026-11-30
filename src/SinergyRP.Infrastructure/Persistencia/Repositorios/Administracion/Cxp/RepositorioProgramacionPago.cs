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
}
