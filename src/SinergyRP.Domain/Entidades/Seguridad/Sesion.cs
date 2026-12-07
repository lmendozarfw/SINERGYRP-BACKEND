using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

public class Sesion
{
    public Guid Id {get; private set;}
    public int IdUsuario { get; private set; }
    public int IdOrganizacion { get; private set; }
    public string TokenRenovacionHash { get; private set; }
    public DateTime FechaCreacion {get; private set;}
    public DateTime FechaExpiracion { get; private set; }
    public DateTime? FechaRevocacion {get; private set;}
    public DateTime? FechaUltimaActividad { get; private set; }
    public string? DireccionIp {get; private set;}
    public string? NombreDispositivo { get; private set; }

    public Usuario Usuario {get; private set;} = null!;
    public Organizacion Organizacion {get; private set;} = null!;

    public bool EstaCaducada => FechaRevocacion != null || FechaExpiracion <= DateTime.UtcNow;
    public Sesion(int idUsuario, int idOrganizacion, string tokenRenovacionHash, DateTime fechaExpiracion, string? direccionIp, string? nombreDispositivo)
    {
        Id = Guid.NewGuid();
        IdUsuario = GuardiaDominio.IdNumerico(idUsuario, nameof(idUsuario));
        IdOrganizacion = GuardiaDominio.IdNumerico(idOrganizacion, nameof(idOrganizacion));
        TokenRenovacionHash = GuardiaDominio.NoEsNullOVacio(tokenRenovacionHash, nameof(tokenRenovacionHash));
        FechaCreacion = DateTime.UtcNow;
        FechaExpiracion = GuardiaDominio.DateTimeNoPredeterminada(fechaExpiracion, nameof(fechaExpiracion));
        DireccionIp = GuardiaDominio.NormalizarString(direccionIp, nameof(direccionIp));
        NombreDispositivo = GuardiaDominio.NormalizarString(nombreDispositivo, nameof(nombreDispositivo));
    }

    public void ActualizarActividad()
    {
        FechaUltimaActividad = DateTime.UtcNow;
    }

    public void Revocar()
    {
        if (FechaRevocacion != null)
        {
            throw new ExcepcionDominio($"La sesión ya se encuentra revocada", TipoErrorDominio.ReglaNegocio, nameof(FechaRevocacion));
        }
        FechaRevocacion = DateTime.UtcNow;
    }

    public void ActualizarTokenRenovacion(string tokenRenovacionHash)
    {
        TokenRenovacionHash = GuardiaDominio.NoEsNullOVacio(tokenRenovacionHash, nameof(tokenRenovacionHash));
    }
}