using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

/// <summary>Solo la entidad Cliente.</summary>
public interface IClienteRepositorio : IRepositorio<Cliente>
{
    void Agregar(Cliente cliente);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken);
    Task<Cliente?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Cliente>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
}
