using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/municipios")]
public sealed class MunicipiosControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearMunicipioSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new CrearMunicipioComando(
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.IdEstado
        ), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarMunicipiosConsulta(ctx, new PaginacionDto(pagina, registros)), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ObtenerMunicipioConsulta(id), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> ListarPorSelector([FromQuery] int? estadoId, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarMunicipiosSelectorConsulta(estadoId), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarMunicipioSolicitud solicitud, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ActualizarMunicipioComando(
            id,
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.IdEstado
        ), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new EliminarMunicipioComando(id), ct));
    }
}
