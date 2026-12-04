using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface IMonedaRepositorio : IRepositorio<Moneda>
{
    void Agregar(Moneda moneda);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int idExcluir, CancellationToken cancellationToken);
    Task<Moneda?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
}
