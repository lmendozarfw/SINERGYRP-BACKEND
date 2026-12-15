using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface IMunicipioRepositorio : IRepositorio<Municipio>, IRepositorioPaginado<Municipio>
{
    void Agregar(Municipio municipio);
    Task<bool> ExistePorCodigoAsync(int idEstado, string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(int idEstado, string codigo, int idExcluir, CancellationToken cancellationToken);
    Task<ICollection<Municipio>> ObtenerParaSelectorAsync(int? idEstado, CancellationToken cancellationToken);
}
