using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Seguridad;

public class TokenRenovacion : EntidadBase
{
    public int UsuarioId { get; private set; }
    public int OrganizacionId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaExpiracion { get; private set; }
    public DateTime? FechaRevocacion { get; private set; }

    private TokenRenovacion() { }

    public TokenRenovacion(int usuarioId, int organizacionId, string tokenHash, DateTime fechaExpiracion)
    {
        UsuarioId = GuardiaDominio.MayorACero(usuarioId, nameof(usuarioId));
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        TokenHash = GuardiaDominio.NoEsNullOVacio(tokenHash, nameof(tokenHash));
        FechaExpiracion = GuardiaDominio.DateTimeNoPredeterminada(fechaExpiracion, nameof(fechaExpiracion));
        FechaCreacion = DateTime.UtcNow;
    }

    public bool EstaActivo => FechaRevocacion is null && FechaExpiracion > DateTime.UtcNow;

    public void Revocar() => FechaRevocacion ??= DateTime.UtcNow;
}