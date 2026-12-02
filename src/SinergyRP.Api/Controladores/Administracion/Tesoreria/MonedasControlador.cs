using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/monedas")]
public sealed class MonedasControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> CrearMoneda(CrearMonedaSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearMonedaComando(ctx, solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> ListarMonedas(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var paginacion = new PaginacionDto(1, 20);
        return Ok(await mediador.Enviar(new ListarMonedasConsulta(ctx, paginacion), ct));
    }
}
