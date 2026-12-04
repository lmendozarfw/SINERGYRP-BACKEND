using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autenticacion;
using SinergyRP.Application.Autenticacion.Dtos;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

[ApiController]
[Route("api/autenticacion")]
public sealed class AutenticacionControlador(IServicioAutenticacion servicio, IMediador mediador) : ControladorApi
{

    [HttpPost("inicio-sesion")]
    [AllowAnonymous]
    [EnableRateLimiting("inicio-sesion")]
    public async Task<IActionResult> InicioSesion(InicioSesionDto solicitud, CancellationToken ct)
    {
        var direccionIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();
        var resultado = await mediador.Enviar(
            new IniciarSesionSolicitud(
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

    // [HttpPost("login")]
    // [AllowAnonymous]
    // [EnableRateLimiting("login")]
    // public async Task<IActionResult> Login(SolicitudLogin s, CancellationToken ct) =>
    //     Responder(await servicio.LoginAsync(s, ct));

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> RenovarTokenAcceso(CancellationToken ct)
    {
        var tokenRenovacion = HttpContext.Request.Cookies["token_renovacion"];
        if (tokenRenovacion is null)
        {
            return Problema(ErrorOperacion.NoEncontrado, "No se ha podido obtener la información de la sesión del usuario.");
        }
        var resultado = await mediador.Enviar(new RenovarTokenAccesoSolicitud(tokenRenovacion), ct);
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

    // [HttpPost("logout")]
    // [AllowAnonymous]
    // public async Task<IActionResult> Logout(SolicitudRenovacion s, CancellationToken ct)
    // {
    //     await servicio.LogoutAsync(s.TokenRenovacion, ct);
    //     return NoContent();
    // }

    [HttpGet("yo")]
    [Authorize]
    public async Task<IActionResult> Yo()
    {
        //if (!TryContexto(out var ctx)) return Unauthorized();
        if (!TryContexto(out var ctx)) return Unauthorized();
        var informacion = await mediador.Enviar(new ObtenerInformacionUsuario(ctx));
        return Responder(informacion);
    }

    // private IActionResult Responder<T>(ResultadoAuth<T> r) =>
    //     r.Exito ? Ok(r.Datos) : Problema(r.Error!.Value);

    // private IActionResult Problema(ErrorAutenticacion e) => e switch
    // {
    //     ErrorAutenticacion.OrganizacionRequerida => Problem(
    //         title: "Debe indicar la organización.", statusCode: 400),
    //     ErrorAutenticacion.ContrasenaInvalida => Problem(
    //         title: "La contraseña actual es incorrecta o la nueva es igual.", statusCode: 400),
    //     ErrorAutenticacion.TokenInvalido => Problem(title: "Sesión inválida.", statusCode: 401),
    //     _ => Problem(title: "Credenciales inválidas.", statusCode: 401)
    // };
} 