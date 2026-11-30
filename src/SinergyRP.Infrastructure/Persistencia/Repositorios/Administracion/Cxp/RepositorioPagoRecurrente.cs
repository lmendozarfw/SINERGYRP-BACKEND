using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxp;

public sealed class RepositorioPagoRecurrente(ApplicationDbContext db) : RepositorioBase<PagoRecurrente>(db), IPagoRecurrenteRepositorio
{
    protected override DbSet<PagoRecurrente> Conjunto => Db.PagosRecurrentes;

    public async Task<IReadOnlyList<PagoRecurrente>> ListarAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.PagosRecurrentes.AsNoTracking()
            .Where(p => p.OrganizacionId == organizacionId && p.Activo && p.FechaEliminacion == null)
            .OrderBy(p => p.Concepto)
            .ToListAsync(cancellationToken);
}
