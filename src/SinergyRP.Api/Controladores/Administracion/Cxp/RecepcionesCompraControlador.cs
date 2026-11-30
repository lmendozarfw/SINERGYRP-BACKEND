using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Recepciones;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Recepción parcial. La orden se cierra cuando todas las partidas llegan al 100%.</summary>
[Route("api/cxp/recepciones")]
public sealed class RecepcionesCompraControlador(IMediador mediador) : ControladorAdministrativo
{
    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarRecepcionSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RegistrarRecepcionComando(ctx, solicitud), ct));
    }
}
