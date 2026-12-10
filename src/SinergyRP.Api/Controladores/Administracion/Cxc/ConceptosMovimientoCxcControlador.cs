using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Conceptos de movimiento de cuentas por cobrar de la organizacion del token.</summary>
[Route("api/cxc/conceptos-movimiento")]
public sealed class ConceptosMovimientoCxcControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarConceptosMovimientoCxcConsulta(ctx), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> Selector(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarConceptosMovimientoCxcSelectorConsulta(ctx), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerConceptoMovimientoCxcConsulta(ctx, id), ct));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearConceptoMovimientoCxcSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearConceptoMovimientoCxcComando(ctx, solicitud), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarConceptoMovimientoCxcSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarConceptoMovimientoCxcComando(ctx, id, solicitud), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarConceptoMovimientoCxcComando(ctx, id), ct));
    }
}