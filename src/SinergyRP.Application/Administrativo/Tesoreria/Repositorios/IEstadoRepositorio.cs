using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface IEstadoRepositorio : IRepositorio<Estado>, IRepositorioPaginado<Estado>
{
    void Agregar(Estado estado);
    Task<bool> ExistePorCodigoAsync(int idPais, string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(int idPais, string codigo, int idExcluir, CancellationToken cancellationToken);
    Task<ICollection<Estado>> ObtenerParaSelectorAsync(int? paisId, CancellationToken cancellationToken = default);

}
