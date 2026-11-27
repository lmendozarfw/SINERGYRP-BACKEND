using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp;

/// <summary>Persistencia de cuentas por pagar. Las entidades devueltas quedan rastreadas para actualizarlas.</summary>
public interface IRepositorioCxp
{
    Task<bool> ExisteCodigoProveedorAsync(int organizacionId, string codigo, CancellationToken ct);
    void Agregar(Proveedor proveedor);
    Task<Proveedor?> ObtenerProveedorAsync(int organizacionId, int id, CancellationToken ct);
    Task<IReadOnlyList<Proveedor>> ListarProveedoresAsync(int organizacionId, CancellationToken ct);

    void Agregar(PagoRecurrente pago);
    Task<IReadOnlyList<PagoRecurrente>> ListarPagosRecurrentesAsync(int organizacionId, CancellationToken ct);

    Task<bool> ExisteFolioOrdenAsync(int organizacionId, string folio, CancellationToken ct);
    void Agregar(OrdenCompra orden);
    Task<OrdenCompra?> ObtenerOrdenAsync(int organizacionId, int id, CancellationToken ct);

    Task<bool> ExisteFolioRecepcionAsync(int ordenCompraId, string folio, CancellationToken ct);
    void Agregar(RecepcionCompra recepcion);
    Task<RecepcionCompra?> ObtenerRecepcionAsync(int id, CancellationToken ct);

    Task<bool> ExisteUuidFacturaAsync(int organizacionId, string uuid, CancellationToken ct);
    void Agregar(FacturaProveedor factura);
    Task<FacturaProveedor?> ObtenerFacturaAsync(int organizacionId, int id, CancellationToken ct);
    Task<IReadOnlyList<FacturaProveedor>> ListarFacturasAsync(int organizacionId, int? proveedorId, bool soloConSaldo, CancellationToken ct);

    Task<bool> ExisteFolioProgramacionAsync(int organizacionId, string folio, CancellationToken ct);
    void Agregar(ProgramacionPago programacion);
    Task<ProgramacionPago?> ObtenerProgramacionAsync(int organizacionId, int id, CancellationToken ct);

    Task<bool> ExisteFolioPagoAsync(int organizacionId, string folio, CancellationToken ct);
    void Agregar(PagoProveedor pago);

    Task<IReadOnlyList<FacturaProveedor>> FacturasParaAntiguedadAsync(int organizacionId, CancellationToken ct);
}
