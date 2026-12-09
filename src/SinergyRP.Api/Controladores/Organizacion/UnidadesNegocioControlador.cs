using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Mediador;
using SinergyRP.Application.UnidadesNegocio.CasosUso;

namespace SinergyRP.Api.Controladores;

[Route("api/unidades-negocio")]
public sealed class UnidadesNegocioControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearUnidadNegocioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearUnidadNegocioComando(
            ctx,
            solicitud.Codigo,
            solicitud.Nombre
        ), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarUnidadesNegocioConsulta(ctx, new PaginacionDto(pagina, registros)), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> ListarUnidadesNegocioSelector(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarUnidadesNegocioSelectorConsulta(ctx.OrganizacionId), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerUnidadNegocioConsulta(ctx, id), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarUnidadNegocioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarUnidadNegocioComando(
            ctx,
            id,
            solicitud.Codigo,
            solicitud.Nombre
        ), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarUnidadNegocioComando(ctx, id), ct));
    }
}
