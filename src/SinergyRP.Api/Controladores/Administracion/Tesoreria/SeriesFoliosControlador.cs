using Microsoft.AspNetCore.Mvc;
using SinergyRP.Api.Controladores;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autenticacion;
using SinergyRP.Application.Mediador;
using SinergyRP.Application.SeriesFolios.CasosUso;

[Route("api/series-folios")]
public sealed class SeriesFoliosControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost()]
    public async Task<IActionResult> Crear(CrearSerieFolioSolicitud solicitud, CancellationToken cancellationToken)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearSerieFolioComando(
            ctx,
            solicitud.IdUnidadNegocio,
            solicitud.TipoDocumento,
            solicitud.Serie,
            solicitud.SiguienteFolio
        ), cancellationToken));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarSerieFolioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(
            new ActualizarSerieFolioComando(
                ctx,
                id,
                solicitud.IdUnidadNegocio,
                solicitud.TipoDocumento,
                solicitud.Serie
            )
        ));
    }

    [HttpGet()]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken cancellationToken = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarSeriesFoliosConsulta(ctx, new PaginacionDto(pagina, registros)), cancellationToken));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarSerieFolioComando(id), ct));
    }
}