using SinergyRP.Application.Autenticacion.Dtos;
using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Domain.Enumeraciones.Seguridad;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record IniciarSesionSolicitud(
    string Codigo,
    string Contrasena,
    int IdOrganizacion,
    string? DireccionIp,
    string? Dispositivo
) : ISolicitud<ResultadoOperacion<RespuestaInicioSesionDto>>;

public sealed class IniciarSesionManejador(
    IUsuarioRepositorio usuarioRepositorio,
    IOrganizacionRepositorio organizacionRepositorio,
    IRestriccionAccesoRepositorio restriccionAccesoRepositorio,
    IHasheadorDeContrasenas hasheador,
    IGeneradorJWT generadorJWT,
    IGeneradorTokensRenovacion generadorTokensRenovacion,
    ISesionRepositorio sesionRepositorio,
    IUnitOfWork unitOfWork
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
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales son incorrectas.");
        }
        var usuario = await usuarioRepositorio.ObtenerPorCodigoAsync(codigo, ct);
        if (usuario is null)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales son incorrectas.");
        }
        if (!hasheador.Verificar(contrasena, usuario.PasswordHash))
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales son incorrectas.");
        }
        // Aquí la empresa si existe, el usuario existe y su contraseña es correcta
        // falta validar que el usuario pertenezca a la empresa.
        var perteneceAOrganizacion = await usuarioRepositorio.PerteneceAOrganizacion(idOrganizacion, usuario.Id,ct);
        if (!perteneceAOrganizacion)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.Validacion, "Las credenciales son incorrectas.");
        }
        // falta validar que no este negado el acceso al sistema
        var restriccionAcceso = await restriccionAccesoRepositorio.ObtenerRestriccionActivaAhora(idOrganizacion, ct);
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
        // generar la Sesion
        var tokenRenovacion = generadorTokensRenovacion.Generar();
        var tokenRenovacionHash = generadorTokensRenovacion.Hashear(tokenRenovacion);
        var sesion = new Sesion(
            usuario.Id,
            idOrganizacion,
            tokenRenovacionHash,
            DateTime.UtcNow.AddDays(15),
            solicitud.DireccionIp,
            solicitud.Dispositivo
        );
        await sesionRepositorio.AgregarAsync(sesion, ct);
        await unitOfWork.SaveChangesAsync(ct);
        var tokenAcceso = generadorJWT.Generate(usuario.Id, idOrganizacion, usuario.Codigo, sesion.Id);
        return ResultadoOperacion<RespuestaInicioSesionDto>.Ok(
            new RespuestaInicioSesionDto(tokenAcceso.TokenAcceso, tokenRenovacion)
        );
    }
}