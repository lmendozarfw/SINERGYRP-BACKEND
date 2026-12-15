using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface IPaisRepositorio : IRepositorio<Pais>, IRepositorioPaginado<Pais>
{
    void Agregar(Pais pais);
    Task<bool> ExistePorCodigoAsync(string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(string codigo, int idExcluir, CancellationToken cancellationToken);
    Task<ICollection<Pais>> ObtenerParaSelectorAsync(CancellationToken cancellationToken);
}
