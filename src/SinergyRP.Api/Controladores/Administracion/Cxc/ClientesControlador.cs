using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>CatÃ¡logo de clientes de la organizaciÃ³n del token.</summary>
[Route("api/cxc/clientes")]
public sealed class ClientesControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearClienteSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearClienteComando(ctx, solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarClientesConsulta(ctx), ct));
    }
}
