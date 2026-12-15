using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/monedas")]
public sealed class MonedasControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> CrearMoneda(CrearMonedaSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearMonedaComando(
            ctx,
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.Decimales
        ), ct));
    }

    [HttpGet]
    public async Task<IActionResult> ListarMonedas([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out _)) return Unauthorized();
        var paginacion = new PaginacionDto(pagina, registros);
        return Responder(await mediador.Enviar(new ListarMonedasConsulta(paginacion), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> ListarSelector(CancellationToken ct)
    {
        if (!TryContexto(out var _)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarMonedasSelectorConsulta(),ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerMoneda(int id, CancellationToken ct)
    {
        if (!TryContexto(out _)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerMonedaConsulta(id), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarMoneda(int id, ActualizarMonedaSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var comando = new ActualizarMonedaComando(
            ctx,
            id,
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.Decimales
        );
        return Responder(await mediador.Enviar(comando, ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarMoneda(int id, CancellationToken ct)
    {
        if (!TryContexto(out _)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarMonedaComando(id), ct));
    }
}
