using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/tipos-cambio")]
public sealed class TiposCambioControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> CrearTipoCambio(CrearTipoCambioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out _)) return Unauthorized();
        var comando = new CrearTipoCambiocomando(
            solicitud.IdMonedaOrigen,
            solicitud.IdMonedaDestino,
            solicitud.Fecha,
            solicitud.TipoCambio,
            solicitud.Fuente
        );
        return Responder(await mediador.Enviar(comando, ct));
    }

    [HttpGet]
    public async Task<IActionResult> ListarTiposCambio([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var paginacion = new PaginacionDto(pagina, registros);
        return Responder(await mediador.Enviar(new ListarTiposCambioConsulta(ctx, paginacion), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> ListarTiposCambioSelector(CancellationToken ct)
    {
        if (!TryContexto(out var _)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarTiposCambioSelectorConsulta(), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarTipoCambio(int id, ActualizarTipoCambioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var _)) return Unauthorized();
        var comando = new ActualizarTipoCambiocomando(
            id,
            solicitud.IdMonedaOrigen,
            solicitud.IdMonedaDestino,
            solicitud.Fecha,
            solicitud.TipoCambio,
            "SinergyRP registro manual"
        );
        return Responder(await mediador.Enviar(comando, ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarTipoCambio(int id, CancellationToken ct)
    {
        if (!TryContexto(out var _)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarTipoCambiocomando(id), ct));
    }
}
