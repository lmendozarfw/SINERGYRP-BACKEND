using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SinergyRP.Application.Autenticacion;

namespace SinergyRP.Api.Controladores;

[ApiController]
[Route("api/auth")]
public sealed class AutenticacionControlador(IServicioAutenticacion servicio) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(SolicitudLogin s, CancellationToken ct) =>
        Responder(await servicio.LoginAsync(s, ct));

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Renovar(SolicitudRenovacion s, CancellationToken ct) =>
        Responder(await servicio.RenovarAsync(s.TokenRenovacion, ct));

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(SolicitudRenovacion s, CancellationToken ct)
    {
        await servicio.LogoutAsync(s.TokenRenovacion, ct);
        return NoContent();
    }

    [HttpPost("cambiar-password")]
    [Authorize]
    public async Task<IActionResult> CambiarPassword(SolicitudCambiarPassword s, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var id)) return Unauthorized();
        var r = await servicio.CambiarPasswordAsync(id, s, ct);
        return r.Exito ? NoContent() : Problema(r.Error!.Value);
    }

    [HttpGet("yo")]
    [Authorize]
    public IActionResult Yo() => Ok(new
    {
        Id = User.FindFirst("sub")?.Value,
        Codigo = User.Identity?.Name,
        OrganizacionId = User.FindFirst("organizacionId")?.Value,
        Roles = User.FindAll("role").Select(c => c.Value)
    });

    private IActionResult Responder<T>(ResultadoAuth<T> r) =>
        r.Exito ? Ok(r.Datos) : Problema(r.Error!.Value);

    private IActionResult Problema(ErrorAutenticacion e) => e switch
    {
        ErrorAutenticacion.OrganizacionRequerida => Problem(
            title: "Debe indicar la organización.", statusCode: 400),
        ErrorAutenticacion.ContrasenaInvalida => Problem(
            title: "La contraseña actual es incorrecta o la nueva es igual.", statusCode: 400),
        ErrorAutenticacion.TokenInvalido => Problem(title: "Sesión inválida.", statusCode: 401),
        _ => Problem(title: "Credenciales inválidas.", statusCode: 401)
    };
}