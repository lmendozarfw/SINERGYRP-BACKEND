using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Seguridad;

public class RestriccionAccesoExcepcion : EntidadBase
{
    public int RestriccionAccesoId {get; private set;}
    public int UsuarioId {get; private set;}

    public RestriccionAcceso RestriccionAcceso {get; private set;} = null!;
    public Usuario Usuario {get; private set;} = null!;

    public RestriccionAccesoExcepcion(int restriccionAccesoId, int usuarioId)
    {
        RestriccionAccesoId = GuardiaDominio.IdNumerico(restriccionAccesoId, nameof(restriccionAccesoId));
        UsuarioId = GuardiaDominio.IdNumerico(usuarioId, nameof(usuarioId));
    }
}
