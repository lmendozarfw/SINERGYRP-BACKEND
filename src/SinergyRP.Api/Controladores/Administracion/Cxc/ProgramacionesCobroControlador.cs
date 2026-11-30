using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Programaciones;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Proyección de cobranza. Tesorería prepara; Dirección autoriza o rechaza.</summary>
[Route("api/cxc/programaciones")]
public sealed class ProgramacionesCobroControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearProgramacionCobroSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearProgramacionCobroComando(ctx, solicitud), ct));
    }

    [HttpPost("{id:int}/enviar")]
    public async Task<IActionResult> Enviar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EnviarProgramacionCobroComando(ctx, id), ct));
    }

    [HttpPost("{id:int}/autorizar")]
    public async Task<IActionResult> Autorizar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new AutorizarProgramacionCobroComando(ctx, id), ct));
    }

    [HttpPost("{id:int}/rechazar")]
    public async Task<IActionResult> Rechazar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RechazarProgramacionCobroComando(ctx, id), ct));
    }
}
