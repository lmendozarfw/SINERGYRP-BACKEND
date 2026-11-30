using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.PagosRecurrentes;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Catálogo de pagos recurrentes. El día solo puede ser 15 o 30.</summary>
[Route("api/cxp/pagos-recurrentes")]
public sealed class PagosRecurrentesControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearPagoRecurrenteSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearPagoRecurrenteComando(ctx, solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarPagosRecurrentesConsulta(ctx), ct));
    }
}
