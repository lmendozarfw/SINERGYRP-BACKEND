using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Documentos;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Factura de venta, notas de cargo y notas de crédito. El UUID es único.</summary>
[Route("api/cxc/documentos")]
public sealed class DocumentosCobroControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarDocumentoCobroSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RegistrarDocumentoCobroComando(ctx, solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? clienteId, [FromQuery] bool soloConSaldo, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarDocumentosCobroConsulta(ctx, clienteId, soloConSaldo), ct));
    }
}
