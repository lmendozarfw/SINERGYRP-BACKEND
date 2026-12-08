using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record ObtenerInformacionUsuarioComando(
    ContextoOperacion contexto
) : ISolicitud<Resultado<RespuestaYoDto>>;

public sealed class ObtenerInformacionUsuarioManejador
(
    IUsuarioRepositorio usuarioRepositorio
) : IManejadorSolicitud<ObtenerInformacionUsuarioComando, Resultado<RespuestaYoDto>>
{
    public async Task<Resultado<RespuestaYoDto>> Ejecutar(ObtenerInformacionUsuarioComando solicitud, CancellationToken ct)
    {
        var idUsuario = solicitud.contexto.UsuarioId;
        var idOrganizacion = solicitud.contexto.OrganizacionId;
        var usuario = await usuarioRepositorio.ObtenerPorIdAsync(idUsuario, ct);
        if (usuario == null)
        {
            return Resultado<RespuestaYoDto>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado la información del usuario.");
        }
        var tieneMembresia = await usuarioRepositorio.PerteneceAOrganizacion(idOrganizacion, idUsuario, ct);
        if (!tieneMembresia)
        {
            return Resultado<RespuestaYoDto>.Falla(ErrorOperacion.NoAutorizado, "El usuario no pertenece a la empresa.");
        }
        var permisos = await usuarioRepositorio.ObtenerCodigosPermisos(idOrganizacion, idUsuario, ct);
        var roles = await usuarioRepositorio.ObtenerCodigosRoles(idOrganizacion, idUsuario, ct);
        var respuesta = new RespuestaYoDto(usuario.Nombre, usuario.Codigo, permisos.ToList(), roles.ToList());
        return Resultado<RespuestaYoDto>.Ok(respuesta);
    }
}