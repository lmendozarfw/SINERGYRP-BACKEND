namespace SinergyRP.Application.Decoradores.Seguridad;
public interface IAutorizacionServicio
{
    Task<bool> TienePermisosAsync(IEnumerable<string> permisos, CancellationToken ct);
} 