using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc;

namespace SinergyRP.Api.Controladores;

/// <summary>
/// Cuentas por cobrar: cliente, factura de venta, notas de cargo y de crédito,
/// proyección de cobranza (Tesorería / Dirección) y cobro con complemento de pago.
/// </summary>
[Route("api/cxc")]
public sealed class CuentasPorCobrarControlador(IServicioCxc servicio) : ControladorAdministrativo
{
    /// <summary>Alta de cliente.</summary>
    [HttpPost("clientes")]
    public async Task<IActionResult> CrearCliente(SolicitudCliente s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.CrearClienteAsync(ctx, s, ct));
    }

    /// <summary>Catálogo de clientes activos de la organización.</summary>
    [HttpGet("clientes")]
    public async Task<IActionResult> ListarClientes(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await servicio.ListarClientesAsync(ctx, ct));
    }

    /// <summary>
    /// Registra factura de venta, nota de cargo a cliente, nota de cargo a proveedor o nota de crédito.
    /// </summary>
    [HttpPost("documentos")]
    public async Task<IActionResult> RegistrarDocumento(SolicitudDocumentoCobro s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.RegistrarDocumentoAsync(ctx, s, ct));
    }

    /// <summary>Documentos de cobro. soloConSaldo=true omite los ya cobrados y los cancelados.</summary>
    [HttpGet("documentos")]
    public async Task<IActionResult> ListarDocumentos([FromQuery] int? clienteId, [FromQuery] bool soloConSaldo, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await servicio.ListarDocumentosAsync(ctx, clienteId, soloConSaldo, ct));
    }

    /// <summary>Proyección de cobranza.</summary>
    [HttpPost("programaciones")]
    public async Task<IActionResult> CrearProgramacion(SolicitudProgramacionCobro s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.CrearProgramacionAsync(ctx, s, ct));
    }

    /// <summary>Envía la proyección a revisión.</summary>
    [HttpPost("programaciones/{id:int}/enviar")]
    public async Task<IActionResult> EnviarProgramacion(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.EnviarProgramacionAsync(ctx, id, ct));
    }

    /// <summary>Autoriza la proyección.</summary>
    [HttpPost("programaciones/{id:int}/autorizar")]
    public async Task<IActionResult> AutorizarProgramacion(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.AutorizarProgramacionAsync(ctx, id, ct));
    }

    /// <summary>Rechaza la proyección en revisión.</summary>
    [HttpPost("programaciones/{id:int}/rechazar")]
    public async Task<IActionResult> RechazarProgramacion(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.RechazarProgramacionAsync(ctx, id, ct));
    }

    /// <summary>
    /// Registra el ingreso, lo aplica a documentos y guarda referencia bancaria y UUID del complemento de pago.
    /// Si se indica programación, debe estar Autorizada.
    /// </summary>
    [HttpPost("cobros")]
    public async Task<IActionResult> RegistrarCobro(SolicitudCobroCliente s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.RegistrarCobroAsync(ctx, s, ct));
    }

    /// <summary>Antigüedad de saldos de clientes.</summary>
    [HttpGet("reportes/antiguedad")]
    public async Task<IActionResult> Antiguedad([FromQuery] DateOnly? corte, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await servicio.AntiguedadAsync(ctx, corte, ct));
    }

    /// <summary>Estado de cuenta del cliente</summary>
    [HttpGet("reportes/estado-cuenta/{clienteId:int}")]
    public async Task<IActionResult> EstadoCuenta(int clienteId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.EstadoCuentaAsync(ctx, clienteId, ct));
    }
}
