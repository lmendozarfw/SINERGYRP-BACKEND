using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios;

public sealed class RepositorioCxc(ApplicationDbContext db) : IRepositorioCxc
{
    public Task<bool> ExisteCodigoClienteAsync(int organizacionId, string codigo, CancellationToken ct) =>
        db.Clientes.AnyAsync(c => c.OrganizacionId == organizacionId && c.Codigo == codigo, ct);

    public void Agregar(Cliente cliente) => db.Clientes.Add(cliente);

    public Task<Cliente?> ObtenerClienteAsync(int organizacionId, int id, CancellationToken ct) =>
        db.Clientes.FirstOrDefaultAsync(c => c.Id == id && c.OrganizacionId == organizacionId && c.FechaEliminacion == null, ct);

    public async Task<IReadOnlyList<Cliente>> ListarClientesAsync(int organizacionId, CancellationToken ct) =>
        await db.Clientes.AsNoTracking()
            .Where(c => c.OrganizacionId == organizacionId && c.Activo && c.FechaEliminacion == null)
            .OrderBy(c => c.RazonSocial)
            .ToListAsync(ct);

    public Task<bool> ExisteUuidDocumentoAsync(int organizacionId, string uuid, CancellationToken ct) =>
        db.DocumentosCobro.AnyAsync(d => d.OrganizacionId == organizacionId && d.Uuid == uuid, ct);

    public void Agregar(DocumentoCobro documento) => db.DocumentosCobro.Add(documento);

    public Task<DocumentoCobro?> ObtenerDocumentoAsync(int organizacionId, int id, CancellationToken ct) =>
        db.DocumentosCobro.FirstOrDefaultAsync(d => d.Id == id && d.OrganizacionId == organizacionId, ct);

    public async Task<IReadOnlyList<DocumentoCobro>> ListarDocumentosAsync(int organizacionId, int? clienteId, bool soloConSaldo, CancellationToken ct) =>
        await db.DocumentosCobro.AsNoTracking()
            .Include(d => d.Cliente)
            .Where(d => d.OrganizacionId == organizacionId
                        && (clienteId == null || d.ClienteId == clienteId)
                        && (!soloConSaldo || d.SaldoPendiente > 0)
                        && d.Estado != EstadoDocumentoCobro.Cancelada)
            .OrderBy(d => d.FechaDocumento)
            .ToListAsync(ct);

    public Task<bool> ExisteFolioProgramacionAsync(int organizacionId, string folio, CancellationToken ct) =>
        db.ProgramacionesCobro.AnyAsync(p => p.OrganizacionId == organizacionId && p.Folio == folio, ct);

    public void Agregar(ProgramacionCobro programacion) => db.ProgramacionesCobro.Add(programacion);

    public Task<ProgramacionCobro?> ObtenerProgramacionAsync(int organizacionId, int id, CancellationToken ct) =>
        db.ProgramacionesCobro.FirstOrDefaultAsync(p => p.Id == id && p.OrganizacionId == organizacionId, ct);

    public Task<bool> ExisteFolioCobroAsync(int organizacionId, string folio, CancellationToken ct) =>
        db.CobrosCliente.AnyAsync(c => c.OrganizacionId == organizacionId && c.Folio == folio, ct);

    public void Agregar(CobroCliente cobro) => db.CobrosCliente.Add(cobro);
}
