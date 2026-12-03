using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autenticacion.Dtos;
using SinergyRP.Application.Autenticacion.Repositorios;
using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones.Seguridad;
using SinergyRP.Application.Administrativo;

public sealed record IniciarSesionSolicitud(
    string Codigo,
    string Contrasena,
    int IdOrganizacion
) : ISolicitud<ResultadoOperacion<RespuestaInicioSesionDto>>;

public sealed class IniciarSesionManejador(
    IUsuarioRepositorio usuarioRepositorio,
    IOrganizacionRepositorio organizacionRepositorio,
    IRestriccionAccesoRepositorio restriccionAccesoRepositorio,
    IHasheadorDeContrasenas hasheador,
    IGeneradorJWT generadorJWT
) : IManejadorSolicitud<IniciarSesionSolicitud, ResultadoOperacion<RespuestaInicioSesionDto>>
{
    public async Task<ResultadoOperacion<RespuestaInicioSesionDto>> Ejecutar(IniciarSesionSolicitud solicitud, CancellationToken ct)
    {
        var codigo = solicitud.Codigo;
        var contrasena = solicitud.Contrasena;
        var idOrganizacion = solicitud.IdOrganizacion;
        if (string.IsNullOrEmpty(codigo) || codigo is null)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "El código de usuario es requerido.");
        }
        if (string.IsNullOrEmpty(contrasena) || contrasena is null)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "La contraseña de usuario es requerida.");
        }
        var existeOrganizacion = await organizacionRepositorio.ExistePorIdAsync(idOrganizacion, ct);
        // A propósito los mensajes de error referentes a utenticación van a ser generales
        // para no dar información especifica que pueda provocar intentos de robos de identidad.
        if (!existeOrganizacion)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales sin incorrectas.");
        }
        var usuario = await usuarioRepositorio.ObtenerPorCodigoAsync(codigo, ct);
        if (usuario is null)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales sin incorrectas.");
        }
        if (!hasheador.Verificar(contrasena, usuario.PasswordHash))
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales sin incorrectas.");
        }
        // Aquí la empresa si existe, el usuario existe y su contraseña es correcta
        // falta validar que el usuario pertenezca a la empresa.
        var perteneceAOrganizacion = await usuarioRepositorio.PerteneceAOrganizacion(idOrganizacion, usuario.Id,ct);
        if (!perteneceAOrganizacion)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales sin incorrectas.");
        }
        // falta validar que no este negado el acceso al sistema
        var restriccionAcceso = await restriccionAccesoRepositorio.ObtenerRestriccionActivaAhora(ct);
        if (restriccionAcceso != null)
        {
            // Verificar si aplica para todos
            if (restriccionAcceso.Alcance == AlcanceRestriccionAcceso.TODOS)
            {
                return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.NoAutorizado, restriccionAcceso.Mensaje);
            }
            // Verificar si aplica para este usuario en específico
            if (restriccionAcceso.Alcance == AlcanceRestriccionAcceso.USUARIOS_ESPECIFICOS)
            {
                if (await restriccionAccesoRepositorio.EsUsuarioRestringido(restriccionAcceso.Id, usuario.Id, ct))
                {
                    return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.NoAutorizado, restriccionAcceso.Mensaje);
                }
            }
            // Verificar si NO es una excepcion de acceso
            if (restriccionAcceso.Alcance == AlcanceRestriccionAcceso.TODOS_EXCEPTO_USURIOS)
            {
                if (!await restriccionAccesoRepositorio.EsUsuarioExcepcion(restriccionAcceso.Id, usuario.Id, ct))
                {
                    return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.NoAutorizado, restriccionAcceso.Mensaje);
                }
            }
        }
        var tokenAcceso = generadorJWT.Generate(usuario.Id, idOrganizacion, usuario.Codigo);
        return ResultadoOperacion<RespuestaInicioSesionDto>.Ok(new RespuestaInicioSesionDto(tokenAcceso.TokenAcceso));
    }
}