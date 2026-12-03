namespace SinergyRP.Application.Seguridad;

public sealed record JwtResultado(string TokenAcceso, DateTime FechaExpiracion);

public interface IGeneradorJWT
{
    JwtResultado Generate(
        int UsuarioId,
        int OrganizacionId,
        string Username,
        IEnumerable<string>? roles = null
    );
}
