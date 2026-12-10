using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.CatalogosSat;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/catalogos-sat")]
[Authorize]
public sealed class CatalogosSatControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpGet("{catalogo}/selector")]
    public async Task<IActionResult> ListarSelector(string catalogo, CancellationToken ct)
    {
        if (!TryContexto(out _)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarCatalogosSatSelectorConsulta(catalogo), ct));
    }

    [HttpGet("{catalogo}")]
    public async Task<IActionResult> Obtener(
        string catalogo,
        [FromQuery] int pagina = 1,
        [FromQuery] int registros = 20,
        [FromQuery] string? busqueda = null,
        [FromQuery] bool soloActivos = false,
        CancellationToken ct = default)
    {
        if (!TryContexto(out _)) return Unauthorized();
        var consulta = new ObtenerCatalogoSatConsulta(catalogo, new PaginacionDto(pagina, registros), busqueda, soloActivos);
        return Responder(await mediador.Enviar(consulta, ct));
    }
}
