using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Clasificación de clientes de la organización del token. El código es único aunque la clasificación se elimine.</summary>
[Route("api/cxc/clasificaciones-cliente")]
public sealed class ClasificacionesClienteControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarClasificacionesClienteConsulta(ctx), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> Selector(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarClasificacionesClienteSelectorConsulta(ctx), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerClasificacionClienteConsulta(ctx, id), ct));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearClasificacionClienteSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearClasificacionClienteComando(ctx, solicitud), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarClasificacionClienteSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarClasificacionClienteComando(ctx, id, solicitud), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarClasificacionClienteComando(ctx, id), ct));
    }
}
