using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autorizacion.CasosUso.Organizacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

[Route("api/organizaciones")]
public class OrganizacionesControlador(IMediador mediador) : ControladorApi
{
    [HttpGet("selector")]
    public async Task<IActionResult> ListarOrganizacionesSelector(CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ListarOrganizacionesSelectorSolicitud(), ct));
    }

    [HttpGet("por-usuario")]
    [Authorize]
    public async Task<IActionResult> ListarOrganizacionesPorUsuario(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new OrganizacionesPorUsuarioSolicitud(ctx), ct));
    }
}