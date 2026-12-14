using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

public interface IClasificacionClienteRepositorio : IRepositorio<ClasificacionCliente>
{
    void Agregar(ClasificacionCliente clasificacion);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int? excluirId, CancellationToken cancellationToken);
    Task<ClasificacionCliente?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClasificacionCliente>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClasificacionCliente>> ListarActivasAsync(int organizacionId, CancellationToken cancellationToken);
}
