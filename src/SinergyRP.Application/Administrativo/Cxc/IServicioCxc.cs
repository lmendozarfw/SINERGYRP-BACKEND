using SinergyRP.Application.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxc;

/// <summary>
/// Casos de uso de cuentas por cobrar: cliente, documentos (factura y notas),
/// proyección de cobranza con autorización y aplicación del cobro con complemento de pago.
/// </summary>
public interface IServicioCxc
{
    Task<ResultadoOperacion<ClienteRespuesta>> CrearClienteAsync(ContextoOperacion ctx, SolicitudCliente s, CancellationToken ct);
    Task<IReadOnlyList<ClienteRespuesta>> ListarClientesAsync(ContextoOperacion ctx, CancellationToken ct);

    Task<ResultadoOperacion<DocumentoCobroRespuesta>> RegistrarDocumentoAsync(ContextoOperacion ctx, SolicitudDocumentoCobro s, CancellationToken ct);
    Task<IReadOnlyList<DocumentoCobroRespuesta>> ListarDocumentosAsync(ContextoOperacion ctx, int? clienteId, bool soloConSaldo, CancellationToken ct);

    Task<ResultadoOperacion<ProgramacionCobroRespuesta>> CrearProgramacionAsync(ContextoOperacion ctx, SolicitudProgramacionCobro s, CancellationToken ct);
    Task<ResultadoOperacion<ProgramacionCobroRespuesta>> EnviarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct);
    Task<ResultadoOperacion<ProgramacionCobroRespuesta>> AutorizarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct);
    Task<ResultadoOperacion<ProgramacionCobroRespuesta>> RechazarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct);

    Task<ResultadoOperacion<CobroClienteRespuesta>> RegistrarCobroAsync(ContextoOperacion ctx, SolicitudCobroCliente s, CancellationToken ct);

    Task<IReadOnlyList<LineaAntiguedadRespuesta>> AntiguedadAsync(ContextoOperacion ctx, DateOnly? corte, CancellationToken ct);
    Task<ResultadoOperacion<EstadoCuentaCxcRespuesta>> EstadoCuentaAsync(ContextoOperacion ctx, int clienteId, CancellationToken ct);
}
