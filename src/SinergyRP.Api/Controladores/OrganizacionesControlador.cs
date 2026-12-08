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
        return Responder(await mediador.Enviar(new ListarOrganizacionesSelectorConsulta(), ct));
    }

    [HttpGet("por-usuario")]
    [Authorize]
    public async Task<IActionResult> ListarOrganizacionesPorUsuario(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new OrganizacionesPorUsuarioConsulta(ctx), ct));
    }
}