using System.Collections.ObjectModel;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface ITipoIvaRepositorio : IRepositorio<TipoIva>, IRepositorioPaginado<TipoIva>
{
    Task<bool> ExistePorCodigo(string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoExceptoPropioAsync(int id, string codigo, CancellationToken cancellationToken);
    Task<ICollection<TipoIva>> ObtenerParaSelectorAsync(CancellationToken cancellationToken);
}
