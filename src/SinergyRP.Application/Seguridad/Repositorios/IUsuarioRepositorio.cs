using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.Seguridad.Repositorios;

public interface IUsuarioRepositorio : IRepositorio<Usuario>
{
    Task<Usuario?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken);
    Task<bool> PerteneceAOrganizacion(int idOrganizacion, int idUsuario, CancellationToken cancellationToken);
}
