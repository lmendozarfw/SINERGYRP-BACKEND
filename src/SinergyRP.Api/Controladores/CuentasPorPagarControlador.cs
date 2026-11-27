using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp;

namespace SinergyRP.Api.Controladores;

/// <summary>
/// Cuentas por pagar: proveedor, pagos recurrentes, orden de compra, recepción parcial,
/// factura con validación 3-tripartita, programación (Tesorería / Dirección) y pago.
/// La organización sale del token. Roles requeridos en el flujo: TESORERIA y DIRECCION.
/// </summary>
[Route("api/cxp")]
public sealed class CuentasPorPagarControlador(IServicioCxp servicio) : ControladorAdministrativo
{
    /// <summary>Alta de proveedor</summary>
    [HttpPost("proveedores")]
    public async Task<IActionResult> CrearProveedor(SolicitudProveedor s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.CrearProveedorAsync(ctx, s, ct));
    }

    /// <summary>Catálogo de proveedores activos de la organización.</summary>
    [HttpGet("proveedores")]
    public async Task<IActionResult> ListarProveedores(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await servicio.ListarProveedoresAsync(ctx, ct));
    }

    /// <summary>Estatus de contrarrecibo que bloquea el pago hasta liberarlo.</summary>
    [HttpPut("proveedores/{id:int}/contrarrecibo")]
    public async Task<IActionResult> Contrarrecibo(int id, SolicitudContrarrecibo s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.DefinirContrarreciboAsync(ctx, id, s.RequiereContrarrecibo, ct));
    }

    /// <summary>Catálogo de pagos recurrentes.</summary>
    [HttpPost("pagos-recurrentes")]
    public async Task<IActionResult> CrearPagoRecurrente(SolicitudPagoRecurrente s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.CrearPagoRecurrenteAsync(ctx, s, ct));
    }

    /// <summary>Lista los pagos recurrentes activos.</summary>
    [HttpGet("pagos-recurrentes")]
    public async Task<IActionResult> ListarPagosRecurrentes(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await servicio.ListarPagosRecurrentesAsync(ctx, ct));
    }

    /// <summary>Crea la orden de compra abierta con sus partidas.</summary>
    [HttpPost("ordenes-compra")]
    public async Task<IActionResult> CrearOrden(SolicitudOrdenCompra s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.CrearOrdenAsync(ctx, s, ct));
    }

    /// <summary>Consulta la orden y el avance recibido de cada partida.</summary>
    [HttpGet("ordenes-compra/{id:int}")]
    public async Task<IActionResult> ObtenerOrden(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.ObtenerOrdenAsync(ctx, id, ct));
    }

    /// <summary>
    /// Recepción parcial por partida.
    /// </summary>
    [HttpPost("recepciones")]
    public async Task<IActionResult> RegistrarRecepcion(SolicitudRecepcion s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.RegistrarRecepcionAsync(ctx, s, ct));
    }

    /// <summary>
    /// Registra el CFDI y ejecuta la validación 3-tripartita (proveedor, orden y recepción).
    /// </summary>
    [HttpPost("facturas")]
    public async Task<IActionResult> RegistrarFactura(SolicitudFacturaProveedor s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.RegistrarFacturaAsync(ctx, s, ct));
    }

    /// <summary>Facturas de la organización. soloConSaldo=true deja fuera las liquidadas.</summary>
    [HttpGet("facturas")]
    public async Task<IActionResult> ListarFacturas([FromQuery] int? proveedorId, [FromQuery] bool soloConSaldo, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await servicio.ListarFacturasAsync(ctx, proveedorId, soloConSaldo, ct));
    }

    /// <summary>Propuesta de pago. Rol TESORERIA. IncluirEnPago=false deja la factura fuera del monto.</summary>
    [HttpPost("programaciones")]
    public async Task<IActionResult> CrearProgramacion(SolicitudProgramacionPago s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.CrearProgramacionAsync(ctx, s, ct));
    }

    /// <summary>Pasa la programación de pagos de Borrador a EnRevision. Rol TESORERIA.</summary>
    [HttpPost("programaciones/{id:int}/enviar")]
    public async Task<IActionResult> EnviarProgramacion(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.EnviarProgramacionAsync(ctx, id, ct));
    }

    /// <summary>Autoriza la programación de pagos. Rol DIRECCION.</summary>
    public async Task<IActionResult> AutorizarProgramacion(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.AutorizarProgramacionAsync(ctx, id, ct));
    }

    /// <summary>Rechaza la programación de pagos en revisión. Rol DIRECCION.</summary>
    [HttpPost("programaciones/{id:int}/rechazar")]
    public async Task<IActionResult> RechazarProgramacion(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.RechazarProgramacionAsync(ctx, id, ct));
    }

    /// <summary>
    /// Aplica el pago a facturas, baja el saldo y marca la fecha real.
    /// Si hay programación, debe estar Autorizada.
    /// </summary>
    [HttpPost("pagos")]
    public async Task<IActionResult> RegistrarPago(SolicitudPagoProveedor s, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.RegistrarPagoAsync(ctx, s, ct));
    }

    /// <summary>Antigüedad de saldos.</summary>
    [HttpGet("reportes/antiguedad")]
    public async Task<IActionResult> Antiguedad([FromQuery] DateOnly? corte, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await servicio.AntiguedadAsync(ctx, corte, ct));
    }

    /// <summary>Estado de cuenta del proveedor: facturas y saldo pendiente.</summary>
    [HttpGet("reportes/estado-cuenta/{proveedorId:int}")]
    public async Task<IActionResult> EstadoCuenta(int proveedorId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await servicio.EstadoCuentaAsync(ctx, proveedorId, ct));
    }
}
