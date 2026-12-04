using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/paises")]
public sealed class PaisesControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearPaisSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new CrearPaisComando(solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarPaisesConsulta(ctx, new PaginacionDto(pagina, registros)), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ObtenerPaisComando(id), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarPaisSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ActualizarPaisComando(solicitud with { Id = id }), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new EliminarPaisComando(id), ct));
    }
}
