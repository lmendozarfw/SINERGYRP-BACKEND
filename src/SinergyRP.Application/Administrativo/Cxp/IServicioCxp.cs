namespace SinergyRP.Application.Administrativo.Cxp;

/// <summary>
/// Casos de uso de cuentas por pagar: catálogos, orden, recepción parcial,
/// validación 3-tripartita, programación con autorización y aplicación del pago.
/// </summary>
public interface IServicioCxp
{
    Task<ResultadoOperacion<ProveedorRespuesta>> CrearProveedorAsync(ContextoOperacion ctx, SolicitudProveedor s, CancellationToken ct);
    Task<IReadOnlyList<ProveedorRespuesta>> ListarProveedoresAsync(ContextoOperacion ctx, CancellationToken ct);
    Task<ResultadoOperacion<ProveedorRespuesta>> DefinirContrarreciboAsync(ContextoOperacion ctx, int proveedorId, bool requiere, CancellationToken ct);

    Task<ResultadoOperacion<PagoRecurrenteRespuesta>> CrearPagoRecurrenteAsync(ContextoOperacion ctx, SolicitudPagoRecurrente s, CancellationToken ct);
    Task<IReadOnlyList<PagoRecurrenteRespuesta>> ListarPagosRecurrentesAsync(ContextoOperacion ctx, CancellationToken ct);

    Task<ResultadoOperacion<OrdenCompraRespuesta>> CrearOrdenAsync(ContextoOperacion ctx, SolicitudOrdenCompra s, CancellationToken ct);
    Task<ResultadoOperacion<OrdenCompraRespuesta>> ObtenerOrdenAsync(ContextoOperacion ctx, int id, CancellationToken ct);

    Task<ResultadoOperacion<RecepcionRespuesta>> RegistrarRecepcionAsync(ContextoOperacion ctx, SolicitudRecepcion s, CancellationToken ct);

    Task<ResultadoOperacion<FacturaProveedorRespuesta>> RegistrarFacturaAsync(ContextoOperacion ctx, SolicitudFacturaProveedor s, CancellationToken ct);
    Task<IReadOnlyList<FacturaProveedorRespuesta>> ListarFacturasAsync(ContextoOperacion ctx, int? proveedorId, bool soloConSaldo, CancellationToken ct);

    Task<ResultadoOperacion<ProgramacionPagoRespuesta>> CrearProgramacionAsync(ContextoOperacion ctx, SolicitudProgramacionPago s, CancellationToken ct);
    Task<ResultadoOperacion<ProgramacionPagoRespuesta>> EnviarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct);
    Task<ResultadoOperacion<ProgramacionPagoRespuesta>> AutorizarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct);
    Task<ResultadoOperacion<ProgramacionPagoRespuesta>> RechazarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct);

    Task<ResultadoOperacion<PagoProveedorRespuesta>> RegistrarPagoAsync(ContextoOperacion ctx, SolicitudPagoProveedor s, CancellationToken ct);

    Task<IReadOnlyList<LineaAntiguedadRespuesta>> AntiguedadAsync(ContextoOperacion ctx, DateOnly? corte, CancellationToken ct);
    Task<ResultadoOperacion<EstadoCuentaCxpRespuesta>> EstadoCuentaAsync(ContextoOperacion ctx, int proveedorId, CancellationToken ct);
}
