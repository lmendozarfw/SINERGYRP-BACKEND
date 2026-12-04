namespace SinergyRP.Application.Seguridad;

public sealed record JwtResultado(string TokenAcceso, DateTime FechaExpiracion);

public interface IGeneradorJWT
{
    JwtResultado Generate(
        int UsuarioId,
        int OrganizacionId,
        string Username,
        Guid? IdSesion = null,
        IEnumerable<string>? roles = null
    );
}
