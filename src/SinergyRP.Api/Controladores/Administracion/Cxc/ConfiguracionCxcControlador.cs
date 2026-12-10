using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Configuracion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Configuracion de cuentas por cobrar de la organizacion del token.</summary>
[Route("api/cxc/configuracion")]
public sealed class ConfiguracionCxcControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpGet]
    public async Task<IActionResult> Obtener(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ObtenerConfiguracionCxcConsulta(ctx), ct));
    }

    [HttpPut]
    public async Task<IActionResult> Guardar(GuardarConfiguracionCxcSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new GuardarConfiguracionCxcComando(ctx, solicitud), ct));
    }
}