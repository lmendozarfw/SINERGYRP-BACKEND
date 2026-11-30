using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Reportes;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Antigüedad de saldos y estado de cuenta de clientes.</summary>
[Route("api/cxc/reportes")]
public sealed class ReportesCxcControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpGet("antiguedad")]
    public async Task<IActionResult> Antiguedad([FromQuery] DateOnly? corte, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new AntiguedadCxcConsulta(ctx, corte), ct));
    }

    [HttpGet("estado-cuenta/{clienteId:int}")]
    public async Task<IActionResult> EstadoCuenta(int clienteId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EstadoCuentaCxcConsulta(ctx, clienteId), ct));
    }
}
