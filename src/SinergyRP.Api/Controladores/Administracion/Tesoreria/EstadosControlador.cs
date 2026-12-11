using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/estados")]
public sealed class EstadosControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearEstadoSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new CrearEstadoComando(
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.IdPais
        ), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarEstadosConsulta(ctx, new PaginacionDto(pagina, registros)), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> ListarPorSelector([FromQuery] int? paisId, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarEstadosSelectorConsulta(paisId), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ObtenerEstadoConsulta(id), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarEstadoSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ActualizarEstadoComando(
            id,
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.IdPais
        ), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new EliminarEstadoComando(id), ct));
    }
}
