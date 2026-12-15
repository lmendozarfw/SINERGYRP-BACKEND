using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Seguridad;

public interface IUnidadNegocioRepositorio : IRepositorio<UnidadNegocio>, IRepositorioPaginado<UnidadNegocio>
{
    void Agregar(UnidadNegocio unidadNegocio);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int idExcluir, CancellationToken cancellationToken);
    Task<UnidadNegocio?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<ICollection<UnidadNegocio>> ObtenerParaSelectorAsync(int idOrganizacion, CancellationToken cancellationToken);
}
