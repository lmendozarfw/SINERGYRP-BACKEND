using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioDocumentoCobro(ApplicationDbContext db) : RepositorioBase<DocumentoCobro>(db), IDocumentoCobroRepositorio
{
    protected override DbSet<DocumentoCobro> Conjunto => Db.DocumentosCobro;

    public Task<bool> ExistePorUuidAsync(int organizacionId, string uuid, CancellationToken cancellationToken) =>
        Db.DocumentosCobro.AnyAsync(d => d.OrganizacionId == organizacionId && d.Uuid == uuid, cancellationToken);

    public Task<DocumentoCobro?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.DocumentosCobro.FirstOrDefaultAsync(d => d.Id == id && d.OrganizacionId == organizacionId, cancellationToken);

    public async Task<IReadOnlyList<DocumentoCobro>> ListarAsync(int organizacionId, int? clienteId, bool soloConSaldo, CancellationToken cancellationToken) =>
        await Db.DocumentosCobro.AsNoTracking()
            .Include(d => d.Cliente)
            .Where(d => d.OrganizacionId == organizacionId
                        && (clienteId == null || d.ClienteId == clienteId)
                        && (!soloConSaldo || d.SaldoPendiente > 0)
                        && d.Estado != EstadoDocumentoCobro.Cancelada)
            .OrderBy(d => d.FechaDocumento)
            .ToListAsync(cancellationToken);
}
