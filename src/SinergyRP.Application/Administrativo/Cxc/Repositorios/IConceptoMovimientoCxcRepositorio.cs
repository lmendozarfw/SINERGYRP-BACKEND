using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

public interface IConceptoMovimientoCxcRepositorio : IRepositorio<ConceptoMovimientoCxc>
{
    void Agregar(ConceptoMovimientoCxc concepto);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int? excluirId, CancellationToken cancellationToken);
    Task<ConceptoMovimientoCxc?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ConceptoMovimientoCxc>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ConceptoMovimientoCxc>> ListarActivosAsync(int organizacionId, CancellationToken cancellationToken);
}