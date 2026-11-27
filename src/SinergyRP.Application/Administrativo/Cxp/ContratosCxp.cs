using System.ComponentModel.DataAnnotations;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp;

public sealed record SolicitudProveedor(
    [Required, MaxLength(50)] string Codigo,
    [Required, MaxLength(13)] string Rfc,
    [Required, MaxLength(250)] string RazonSocial,
    [MaxLength(250)] string? NombreComercial,
    bool RequiereContrarrecibo,
    [Required, MaxLength(3)] string Moneda,
    [MaxLength(18)] string? Clabe,
    [MaxLength(100)] string? Banco);

public sealed record SolicitudContrarrecibo(bool RequiereContrarrecibo);

public sealed record ProveedorRespuesta(
    int Id, string Codigo, string Rfc, string RazonSocial, string? NombreComercial,
    bool RequiereContrarrecibo, string? Clabe, string? Banco, string Moneda, bool Activo);

public sealed record SolicitudPagoRecurrente(
    [Required, MaxLength(300)] string Concepto,
    decimal MontoEstimado,
    int DiaProgramado,
    int? ProveedorId);

public sealed record PagoRecurrenteRespuesta(
    int Id, int? ProveedorId, string Concepto, decimal MontoEstimado, int DiaProgramado, bool Activo);

public sealed record SolicitudPartidaOrden(
    int NumeroLinea,
    [Required, MaxLength(500)] string Descripcion,
    decimal CantidadOrdenada,
    decimal PrecioUnitario,
    [Required, MaxLength(20)] string UnidadMedida,
    [MaxLength(50)] string? ClaveProducto);

public sealed record SolicitudOrdenCompra(
    int ProveedorId,
    [Required, MaxLength(50)] string Folio,
    TipoCompra TipoCompra,
    DateOnly FechaOrden,
    [Required, MaxLength(3)] string Moneda,
    decimal TipoCambio,
    [MaxLength(1000)] string? Observaciones,
    [Required, MinLength(1)] IReadOnlyList<SolicitudPartidaOrden> Partidas);

public sealed record PartidaOrdenRespuesta(
    int Id, int NumeroLinea, string? ClaveProducto, string Descripcion,
    decimal CantidadOrdenada, decimal CantidadRecibida, decimal PrecioUnitario, string UnidadMedida);

public sealed record OrdenCompraRespuesta(
    int Id, int ProveedorId, string Folio, TipoCompra TipoCompra, EstadoOrdenCompra Estado,
    DateOnly FechaOrden, string Moneda, decimal TipoCambio, decimal MontoTotal,
    IReadOnlyList<PartidaOrdenRespuesta> Partidas);

public sealed record SolicitudPartidaRecepcion(int OrdenCompraPartidaId, decimal Cantidad);

public sealed record SolicitudRecepcion(
    int OrdenCompraId,
    [Required, MaxLength(50)] string Folio,
    DateOnly FechaRecepcion,
    [MaxLength(100)] string? ProgramaEntrega,
    [Required, MinLength(1)] IReadOnlyList<SolicitudPartidaRecepcion> Partidas);

public sealed record RecepcionRespuesta(int Id, int OrdenCompraId, string Folio, DateOnly FechaRecepcion, EstadoOrdenCompra EstadoOrden);

public sealed record SolicitudFacturaProveedor(
    int ProveedorId,
    int OrdenCompraId,
    int? RecepcionCompraId,
    [Required, MaxLength(36)] string Uuid,
    [MaxLength(25)] string? Serie,
    [Required, MaxLength(50)] string Folio,
    DateOnly FechaFactura,
    DateOnly? FechaVencimiento,
    DateOnly? FechaTentativaPago,
    decimal Subtotal,
    decimal Iva,
    decimal Total,
    [Required, MaxLength(3)] string Moneda,
    decimal TipoCambio,
    [MaxLength(500)] string? RutaArchivoPdf,
    [MaxLength(500)] string? RutaArchivoXml,
    [MaxLength(50)] string? FolioValeRecepcionParcial);

public sealed record FacturaProveedorRespuesta(
    int Id, int ProveedorId, int? OrdenCompraId, string Uuid, string Folio,
    DateOnly FechaFactura, DateOnly? FechaTentativaPago, DateOnly? FechaRealPago,
    decimal Total, decimal SaldoPendiente, EstadoFacturaProveedor Estado);

public sealed record SolicitudDetalleProgramacionPago(int FacturaProveedorId, decimal MontoProgramado, bool IncluirEnPago);

public sealed record SolicitudProgramacionPago(
    [Required, MaxLength(50)] string Folio,
    DateOnly FechaProgramacion,
    [Required, MinLength(1)] IReadOnlyList<SolicitudDetalleProgramacionPago> Detalles);

public sealed record ProgramacionPagoRespuesta(
    int Id, string Folio, DateOnly FechaProgramacion, int DiaCorrida,
    EstadoProgramacionPago Estado, decimal MontoTotal);

public sealed record SolicitudAplicacionPago(int FacturaProveedorId, decimal MontoAplicado);

public sealed record SolicitudPagoProveedor(
    int ProveedorId,
    int? ProgramacionPagoId,
    [Required, MaxLength(50)] string Folio,
    DateOnly FechaPago,
    decimal Monto,
    [MaxLength(100)] string? ReferenciaBancaria,
    bool ContrarreciboLiberado,
    [Required, MinLength(1)] IReadOnlyList<SolicitudAplicacionPago> Aplicaciones);

public sealed record PagoProveedorRespuesta(int Id, string Folio, DateOnly FechaPago, decimal Monto, string? ReferenciaBancaria);

public sealed record LineaAntiguedadRespuesta(
    int DocumentoId, string Folio, string Tercero, DateOnly FechaDocumento, DateOnly? FechaVencimiento,
    decimal Total, decimal Saldo, int Dias, string Rango);

public sealed record EstadoCuentaCxpRespuesta(
    int ProveedorId, string RazonSocial, decimal SaldoTotal, IReadOnlyList<FacturaProveedorRespuesta> Facturas);
