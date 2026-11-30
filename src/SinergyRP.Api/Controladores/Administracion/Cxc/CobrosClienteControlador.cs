using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Cobros;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Cobro aplicado a documentos, con referencia bancaria y complemento de pago.</summary>
[Route("api/cxc/cobros")]
public sealed class CobrosClienteControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarCobroClienteSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RegistrarCobroClienteComando(ctx, solicitud), ct));
    }
}
