using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Facturas;

public sealed record FacturaProveedorRespuesta(
    int Id, int ProveedorId, int? OrdenCompraId, string Uuid, string Folio,
    DateOnly FechaFactura, DateOnly? FechaTentativaPago, DateOnly? FechaRealPago,
    decimal Total, decimal SaldoPendiente, EstadoFacturaProveedor Estado);
