using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Catálogo de proveedores de la organización del token.</summary>
[Route("api/cxp/proveedores")]
public sealed class ProveedoresControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearProveedorComando(ctx, solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarProveedoresConsulta(ctx), ct));
    }

    /// <summary>Activa o desactiva el contrarrecibo que bloquea el pago.</summary>
    [HttpPut("{id:int}/contrarrecibo")]
    public async Task<IActionResult> Contrarrecibo(int id, DefinirContrarreciboSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new DefinirContrarreciboComando(ctx, id, solicitud.RequiereContrarrecibo), ct));
    }
}
