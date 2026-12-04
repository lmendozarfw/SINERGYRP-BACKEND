using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.Seguridad.Repositorios;

public interface IRestriccionAccesoRepositorio : IRepositorio<RestriccionAcceso>
{
    Task<RestriccionAcceso?> ObtenerRestriccionActivaAhora(int idOrganizacion, CancellationToken cancellationToken = default);
    Task<bool> EsUsuarioRestringido(int idRestriccionAcceso, int idUsuario, CancellationToken cancellationToken = default);
    Task<bool> EsUsuarioExcepcion(int idRestriccionAcceso, int idUsuario, CancellationToken cancellationToken = default);
}