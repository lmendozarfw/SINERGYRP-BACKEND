using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.OrdenesCompra;

public sealed record PartidaOrdenRespuesta(
    int Id, int NumeroLinea, string? ClaveProducto, string Descripcion,
    decimal CantidadOrdenada, decimal CantidadRecibida, decimal PrecioUnitario, string UnidadMedida);

public sealed record OrdenCompraRespuesta(
    int Id, int ProveedorId, string Folio, TipoCompra TipoCompra, EstadoOrdenCompra Estado,
    DateOnly FechaOrden, string Moneda, decimal TipoCambio, decimal MontoTotal,
    IReadOnlyList<PartidaOrdenRespuesta> Partidas);
