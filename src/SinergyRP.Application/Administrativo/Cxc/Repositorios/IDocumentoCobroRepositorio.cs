using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

/// <summary>Solo documentos de cobro (factura, notas de cargo y de crédito).</summary>
public interface IDocumentoCobroRepositorio : IRepositorio<DocumentoCobro>
{
    void Agregar(DocumentoCobro documento);
    Task<bool> ExistePorUuidAsync(int organizacionId, string uuid, CancellationToken cancellationToken);
    Task<DocumentoCobro?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<DocumentoCobro>> ListarAsync(int organizacionId, int? clienteId, bool soloConSaldo, CancellationToken cancellationToken);
}
