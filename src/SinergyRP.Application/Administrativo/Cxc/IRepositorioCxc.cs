using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc;

/// <summary>Persistencia de cuentas por cobrar.</summary>
public interface IRepositorioCxc
{
    Task<bool> ExisteCodigoClienteAsync(int organizacionId, string codigo, CancellationToken ct);
    void Agregar(Cliente cliente);
    Task<Cliente?> ObtenerClienteAsync(int organizacionId, int id, CancellationToken ct);
    Task<IReadOnlyList<Cliente>> ListarClientesAsync(int organizacionId, CancellationToken ct);

    Task<bool> ExisteUuidDocumentoAsync(int organizacionId, string uuid, CancellationToken ct);
    void Agregar(DocumentoCobro documento);
    Task<DocumentoCobro?> ObtenerDocumentoAsync(int organizacionId, int id, CancellationToken ct);
    Task<IReadOnlyList<DocumentoCobro>> ListarDocumentosAsync(int organizacionId, int? clienteId, bool soloConSaldo, CancellationToken ct);

    Task<bool> ExisteFolioProgramacionAsync(int organizacionId, string folio, CancellationToken ct);
    void Agregar(ProgramacionCobro programacion);
    Task<ProgramacionCobro?> ObtenerProgramacionAsync(int organizacionId, int id, CancellationToken ct);

    Task<bool> ExisteFolioCobroAsync(int organizacionId, string folio, CancellationToken ct);
    void Agregar(CobroCliente cobro);
}
