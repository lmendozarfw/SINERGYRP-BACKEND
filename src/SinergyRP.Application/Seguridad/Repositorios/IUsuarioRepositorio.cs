using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.Seguridad.Repositorios;

public interface IUsuarioRepositorio : IRepositorio
{
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<Usuario?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken);
    Task<bool> PerteneceAOrganizacion(int idOrganizacion, int idUsuario, CancellationToken cancellationToken);

    Task<ICollection<string>> ObtenerCodigosPermisos(int idOrganizacion, int idUsuario, CancellationToken cancellationToken);
    Task<ICollection<string>> ObtenerCodigosRoles(int idOrganizacion, int idUsuario, CancellationToken cancellationToken);
}
