using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.LayoutBancario;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>ProgramaciÃ³n de pago. TesorerÃ­a prepara y envÃ­a; DirecciÃ³n autoriza o rechaza.</summary>
[Route("api/cxp/programaciones")]
public sealed class ProgramacionesPagoControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearProgramacionPagoSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearProgramacionPagoComando(ctx, solicitud), ct));
    }

    [HttpPost("{id:int}/enviar")]
    public async Task<IActionResult> Enviar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EnviarProgramacionPagoComando(ctx, id), ct));
    }

    [HttpPost("{id:int}/autorizar")]
    public async Task<IActionResult> Autorizar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new AutorizarProgramacionPagoComando(ctx, id), ct));
    }

    /// <summary>Datos de la hoja Captura de Bajionet. Con descarga=csv se pegan en el Excel oficial; la macro sigue generando el archivo.</summary>
    [HttpGet("{id:int}/layout-bancario")]
    public async Task<IActionResult> Layout(int id, [FromQuery] int? cuentaOrigenId, [FromQuery] int numeroArchivo = 1, [FromQuery] string? descripcion = null, [FromQuery] string? descarga = null, CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var resultado = await mediador.Enviar(new GenerarLayoutBancoConsulta(ctx, id, cuentaOrigenId, numeroArchivo, descripcion), ct);
        if (descarga == "csv" && resultado.Error is null)
            return File(System.Text.Encoding.UTF8.GetBytes(GenerarLayoutBancoManejador.Csv(resultado.Datos!)), "text/csv", $"layout-bajionet-{id}.csv");
        return Responder(resultado);
    }

    [HttpPost("{id:int}/rechazar")]
    public async Task<IActionResult> Rechazar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new RechazarProgramacionPagoComando(ctx, id), ct));
    }
}
