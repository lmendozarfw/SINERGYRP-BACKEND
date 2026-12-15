using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.Autorizacion.Repositorios;

public interface IOrganizacionRepositorio : IRepositorio
{
    Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken);
    Task<ICollection<Organizacion>> ObtenerParaSelectorAsync(CancellationToken cancellationToken);

    Task<ICollection<Organizacion>> ObtenerPorUsuario(int idUsuario, CancellationToken cancellationToken);
}