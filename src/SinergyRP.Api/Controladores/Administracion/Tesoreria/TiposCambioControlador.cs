using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/tipos-cambio")]
public sealed class TiposCambioControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> CrearTipoCambio(CrearTipoCambioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out _)) return Unauthorized();
        var comando = new CrearTipoCambiocomando(
            solicitud.IdMonedaOrigen,
            solicitud.IdMonedaDestino,
            solicitud.Fecha,
            solicitud.TipoCambio,
            solicitud.Fuente
        );
        return Responder(await mediador.Enviar(comando, ct));
    }
}
