using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioCobroCliente(ApplicationDbContext db) : RepositorioBase<CobroCliente>(db), ICobroClienteRepositorio
{
    protected override DbSet<CobroCliente> Conjunto => Db.CobrosCliente;

    public Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken) =>
        Db.CobrosCliente.AnyAsync(c => c.OrganizacionId == organizacionId && c.Folio == folio, cancellationToken);
}
