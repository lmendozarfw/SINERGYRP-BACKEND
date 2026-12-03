using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Reportes;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>AntigÃ¼edad de saldos y estado de cuenta de proveedores.</summary>
[Route("api/cxp/reportes")]
public sealed class ReportesCxpControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpGet("antiguedad")]
    public async Task<IActionResult> Antiguedad([FromQuery] DateOnly? corte, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new AntiguedadCxpConsulta(ctx, corte), ct));
    }

    [HttpGet("estado-cuenta/{proveedorId:int}")]
    public async Task<IActionResult> EstadoCuenta(int proveedorId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EstadoCuentaCxpConsulta(ctx, proveedorId), ct));
    }
}
