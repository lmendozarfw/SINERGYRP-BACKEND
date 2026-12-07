using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record ObtenerInformacionUsuario(
    ContextoOperacion contexto
) : ISolicitud<ResultadoOperacion<RespuestaYoDto>>;

public sealed class ObtenerInformacionUsuarioManejador
(
    IUsuarioRepositorio usuarioRepositorio
) : IManejadorSolicitud<ObtenerInformacionUsuario, ResultadoOperacion<RespuestaYoDto>>
{
    public async Task<ResultadoOperacion<RespuestaYoDto>> Ejecutar(ObtenerInformacionUsuario solicitud, CancellationToken ct)
    {
        var idUsuario = solicitud.contexto.UsuarioId;
        var idOrganizacion = solicitud.contexto.OrganizacionId;
        var usuario = await usuarioRepositorio.ObtenerPorIdAsync(idUsuario, ct);
        if (usuario == null)
        {
            return ResultadoOperacion<RespuestaYoDto>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado la información del usuario.");
        }
        var tieneMembresia = await usuarioRepositorio.PerteneceAOrganizacion(idOrganizacion, idUsuario, ct);
        if (!tieneMembresia)
        {
            return ResultadoOperacion<RespuestaYoDto>.Falla(ErrorOperacion.NoAutorizado, "El usuario no pertenece a la empresa.");
        }
        var permisos = await usuarioRepositorio.ObtenerCodigosPermisos(idOrganizacion, idUsuario, ct);
        var roles = await usuarioRepositorio.ObtenerCodigosRoles(idOrganizacion, idUsuario, ct);
        var respuesta = new RespuestaYoDto(usuario.Nombre, usuario.Codigo, permisos.ToList(), roles.ToList());
        return ResultadoOperacion<RespuestaYoDto>.Ok(respuesta);
    }
}