using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface IMonedaRepositorio : IRepositorio<Moneda>, IRepositorioPaginado<Moneda>
{
    void Agregar(Moneda moneda);
    Task<bool> ExistePorCodigoAsync(string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(string codigo, int idExcluir, CancellationToken cancellationToken);
    Task<Moneda?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken);
    Task<ICollection<Moneda>> ObtenerParaSelectorAsync(CancellationToken cancellationToken);
}
