using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;
using SinergyRP.Application.Autenticacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/paises")]
public sealed class PaisesControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearPaisSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new CrearPaisComando(
            solicitud.Codigo,
            solicitud.Nombre
        ), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var resultado = await mediador.Enviar(new ListarPaisesConsulta(ctx, new PaginacionDto(pagina, registros)), ct);
        return Ok(resultado);
    }

    [HttpGet("selector")]
    public async Task<IActionResult> ListarPaisesSelector(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarPaisesSelectorConsulta(), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ObtenerPaisConsulta(id), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarPaisSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ActualizarPaisComando(
            id,
            solicitud.Codigo,
            solicitud.Nombre
        ), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new EliminarPaisComando(id), ct));
    }
}
