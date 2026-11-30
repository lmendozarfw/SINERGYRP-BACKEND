using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Pagos;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Aplica el pago a facturas. Si hay programación, debe estar autorizada.</summary>
[Route("api/cxp/pagos")]
public sealed class PagosProveedorControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarPagoProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RegistrarPagoProveedorComando(ctx, solicitud), ct));
    }
}
