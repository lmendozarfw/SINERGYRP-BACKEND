namespace SinergyRP.Application.Seguridad.Repositorios;

public interface ISesionRepositorio
{
    Task AgregarAsync(Sesion sesion, CancellationToken cancellationToken);
    Task<Sesion?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Sesion?> ObtenerPorTokenRenovacionHashAsync(string tokenRenovacionHash, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Sesion>> ObtenerActivasPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Sesion sesion, CancellationToken cancellationToken);
    Task EliminarAsync(Sesion sesion, CancellationToken cancellationToken);
    Task RevocarSesionesPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task RevocarTodasAsync(int? idUsuario, CancellationToken cancellationToken = default);
}
