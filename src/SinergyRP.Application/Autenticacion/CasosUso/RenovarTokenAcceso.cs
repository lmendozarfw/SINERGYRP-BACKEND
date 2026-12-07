using SinergyRP.Application.Autenticacion.Dtos;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record RenovarTokenAccesoSolicitud(
    string TokenRenovacion
) : ISolicitud<ResultadoOperacion<RespuestaInicioSesionDto>>;

public sealed class RenovarTokenAccesoManejador
(
    ISesionRepositorio sesionRepositorio,
    IGeneradorTokensRenovacion generadorTokensRenovacion,
    IGeneradorJWT generadorJWT,
    IUsuarioRepositorio usuarioRepositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<RenovarTokenAccesoSolicitud, ResultadoOperacion<RespuestaInicioSesionDto>>
{
    public async Task<ResultadoOperacion<RespuestaInicioSesionDto>> Ejecutar(RenovarTokenAccesoSolicitud solicitud, CancellationToken ct)
    {
        // Validar sesion desde la cookie
        var tokenRenovacionHash = generadorTokensRenovacion.Hashear(solicitud.TokenRenovacion);
        var sesion = await sesionRepositorio.ObtenerPorTokenRenovacionHashAsync(tokenRenovacionHash, ct);
        if (sesion == null)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado la sesión del usuario.");
        }
        if (sesion.EstaCaducada)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.NoAutorizado, "La sesión del usuario ha caducado.");
        }
        // Generar nuevo JWT
        var usuario = await usuarioRepositorio.ObtenerPorIdAsync(sesion.IdUsuario, ct);
        if (usuario == null)
        {
            return ResultadoOperacion<RespuestaInicioSesionDto>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado el usuario.");
        }
        var tokenAcceso = generadorJWT.Generate(sesion.IdUsuario,sesion.IdOrganizacion, usuario.Nombre, sesion.Id);
        // Generar nuevo token de renovacion
        var tokenRenovacion = generadorTokensRenovacion.Generar();
        var nuevoTokenRenovacionHash = generadorTokensRenovacion.Hashear(tokenRenovacion);
        // Modificar la sesión con el nuevo token de renovacion
        sesion.ActualizarTokenRenovacion(nuevoTokenRenovacionHash);
        await unitOfWork.SaveChangesAsync(ct);
        // Regresar token de acceso y token de renovacion
        return ResultadoOperacion<RespuestaInicioSesionDto>.Ok(
            new RespuestaInicioSesionDto(tokenAcceso.TokenAcceso, tokenRenovacion)
        );
    }
}