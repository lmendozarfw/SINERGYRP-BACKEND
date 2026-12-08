using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;
using SinergyRP.Application.Autenticacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

[Route("api/emisores-fiscales")]
public sealed class EmisoresFiscalesControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearEmisorFiscalSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearEmisorFiscalComando(
            ctx,
            solicitud.IdUnidadNegocio,
            solicitud.Rfc,
            solicitud.RazonSocial,
            solicitud.IdRegimenFiscal,
            solicitud.CodigoPostalExpedicion
        ), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int registros = 20, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ListarEmisoresFiscalesConsulta(ctx, new PaginacionDto(pagina, registros)), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerEmisorFiscalConsulta(ctx, id), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarEmisorFiscalSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarEmisorFiscalComando(
            ctx,
            id,
            solicitud.IdUnidadNegocio,
            solicitud.Rfc,
            solicitud.RazonSocial,
            solicitud.IdRegimenFiscal,
            solicitud.CodigoPostalExpedicion
        ), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarEmisorFiscalComando(ctx, id), ct));
    }
}
