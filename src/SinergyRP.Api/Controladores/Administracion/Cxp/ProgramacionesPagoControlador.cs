using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>ProgramaciÃ³n de pago. TesorerÃ­a prepara y envÃ­a; DirecciÃ³n autoriza o rechaza.</summary>
[Route("api/cxp/programaciones")]
public sealed class ProgramacionesPagoControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearProgramacionPagoSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearProgramacionPagoComando(ctx, solicitud), ct));
    }

    [HttpPost("{id:int}/enviar")]
    public async Task<IActionResult> Enviar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EnviarProgramacionPagoComando(ctx, id), ct));
    }

    [HttpPost("{id:int}/autorizar")]
    public async Task<IActionResult> Autorizar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new AutorizarProgramacionPagoComando(ctx, id), ct));
    }

    [HttpPost("{id:int}/rechazar")]
    public async Task<IActionResult> Rechazar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RechazarProgramacionPagoComando(ctx, id), ct));
    }
}
