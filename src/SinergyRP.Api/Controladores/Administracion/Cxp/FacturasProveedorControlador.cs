using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Facturas;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Facturas de proveedor con validaciÃ³n 3-tripartita y UUID Ãºnico.</summary>
[Route("api/cxp/facturas")]
public sealed class FacturasProveedorControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarFacturaProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RegistrarFacturaProveedorComando(ctx, solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? proveedorId, [FromQuery] bool soloConSaldo, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarFacturasProveedorConsulta(ctx, proveedorId, soloConSaldo), ct));
    }
}
