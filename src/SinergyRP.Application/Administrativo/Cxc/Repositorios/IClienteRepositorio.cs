using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

/// <summary>Solo la entidad Cliente.</summary>
public interface IClienteRepositorio : IRepositorio<Cliente>
{
    void Agregar(Cliente cliente);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int idExcluir, CancellationToken cancellationToken);
    Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, CancellationToken cancellationToken);
    Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, int idExcluir, CancellationToken cancellationToken);
    Task<Cliente?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<Cliente?> ObtenerAgregadoAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<Cliente?> ObtenerDetalleAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IResultadoPaginado<Cliente>> ListarAsync(int organizacionId, PaginacionDto paginacion, CancellationToken cancellationToken);
    Task<bool> ExisteConClasificacionAsync(int organizacionId, int clasificacionClienteId, CancellationToken cancellationToken);
}
