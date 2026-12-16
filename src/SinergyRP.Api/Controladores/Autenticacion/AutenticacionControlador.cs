using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autenticacion.CasosUso;
using SinergyRP.Application.Autenticacion.Dtos;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

[ApiController]
[Route("api/autenticacion")]
public sealed class AutenticacionControlador(IMediador mediador) : ControladorApi
{

    [HttpPost("inicio-sesion")]
    public async Task<IActionResult> InicioSesion(InicioSesionDto solicitud, CancellationToken ct)
    {
        var direccionIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();
        var resultado = await mediador.Enviar(
            new IniciarSesionComando(
                solicitud.Codigo,
                solicitud.Contrasena,
                solicitud.IdOrganizacion,
                direccionIp,
                userAgent
            ), ct);

        if (!resultado.Exito)
        {
            return Problema(resultado.Error!.Value, resultado.Detalle);
        }

        Response.Cookies.Append(
            "token_renovacion",
            resultado.Datos!.tokenRenovacion,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(15),
                Path = "/api/autenticacion"
            }
        );

        return Ok(new { TokenAcceso = resultado.Datos!.TokenAcceso });
    }

    [HttpPost("renovar-acceso")]
    public async Task<IActionResult> RenovarTokenAcceso(CancellationToken ct)
    {
        var tokenRenovacion = HttpContext.Request.Cookies["token_renovacion"];
        if (tokenRenovacion is null)
        {
            return Problema(ErrorOperacion.NoEncontrado, "No se ha podido obtener la información de la sesión del usuario.");
        }
        var resultado = await mediador.Enviar(new RenovarTokenAccesoConsulta(tokenRenovacion), ct);
        if (!resultado.Exito)
        {
            return Problema(resultado.Error!.Value, resultado.Detalle);
        }

        Response.Cookies.Append(
            "token_renovacion",
            resultado.Datos!.tokenRenovacion,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(15),
                Path = "/api/autenticacion"
            }
        );

        return Ok(new { TokenAcceso = resultado.Datos!.TokenAcceso });
    }

    [HttpPost("cerrar-sesion")]
    [AllowAnonymous]
    public async Task<IActionResult> CerrarSesion(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var resultado = await mediador.Enviar(new CerrarSesionComando(ctx), ct);
        return Responder(resultado);
    }
    
    [HttpPut("cerrar-todas-las-sesiones")]
    public async Task<IActionResult> CerrarTodasLasSesiones(CerrarTodasLasSesionsSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var idUsuario = ctx.UsuarioId;
        var resultado = await mediador.Enviar(new CerrarTodasLasSesionesComando(solicitud.ExcluyeUsuarioEjecutor ? idUsuario : null), ct);
        return Responder<bool>(resultado);

    }

    [HttpGet("yo")]
    [Authorize]
    public async Task<IActionResult> Yo()
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var informacion = await mediador.Enviar(new ObtenerInformacionUsuarioComando(ctx));
        return Responder(informacion);
    }
} 