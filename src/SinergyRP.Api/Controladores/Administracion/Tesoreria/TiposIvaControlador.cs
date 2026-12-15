using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/tipos-iva")]
public sealed class TiposIvaControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> CrearTipoIva(CrearTipoIvaSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out _)) return Unauthorized();
        var comando = new CrearTipoIvacomando(
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.Tasa
        );
        return Responder(await mediador.Enviar(comando, ct));
    }

    [HttpGet]
    public async Task<IActionResult> ListarTiposIva([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var paginacion = new PaginacionDto(pagina, registros);
        return Responder(await mediador.Enviar(new ListarTiposIvaConsulta(ctx, paginacion), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> ListarTiposIvaSelector(CancellationToken ct)
    {
        if (!TryContexto(out var _)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarTiposIvaSelectorConsulta(), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarTipoIva(int id, ActualizarTipoIvaSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var _)) return Unauthorized();
        var comando = new ActualizarTipoIvacomando(
            id,
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.Tasa
        );
        return Responder(await mediador.Enviar(comando, ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarTipoIva(int id, CancellationToken ct)
    {
        if (!TryContexto(out var _)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarTipoIvacomando(id), ct));
    }
}
