using System.ComponentModel.DataAnnotations;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc;

public sealed record SolicitudCliente(
    [Required, MaxLength(50)] string Codigo,
    [Required, MaxLength(13)] string Rfc,
    [Required, MaxLength(250)] string RazonSocial,
    [MaxLength(250)] string? NombreComercial);

public sealed record ClienteRespuesta(int Id, string Codigo, string Rfc, string RazonSocial, string? NombreComercial, bool Activo);

public sealed record SolicitudDocumentoCobro(
    int ClienteId,
    TipoDocumentoCobro TipoDocumento,
    [Required, MaxLength(36)] string Uuid,
    [MaxLength(25)] string? Serie,
    [Required, MaxLength(50)] string Folio,
    DateOnly FechaDocumento,
    DateOnly? FechaVencimiento,
    decimal Subtotal,
    decimal Iva,
    decimal Total,
    [Required, MaxLength(3)] string Moneda,
    [MaxLength(500)] string? RutaArchivoPdf,
    [MaxLength(500)] string? RutaArchivoXml);

public sealed record DocumentoCobroRespuesta(
    int Id, int ClienteId, TipoDocumentoCobro TipoDocumento, string Uuid, string Folio,
    DateOnly FechaDocumento, DateOnly? FechaVencimiento, decimal Total, decimal SaldoPendiente, EstadoDocumentoCobro Estado);

public sealed record SolicitudDetalleProgramacionCobro(int DocumentoCobroId, decimal MontoProgramado);

public sealed record SolicitudProgramacionCobro(
    [Required, MaxLength(50)] string Folio,
    DateOnly FechaProgramacion,
    [Required, MinLength(1)] IReadOnlyList<SolicitudDetalleProgramacionCobro> Detalles);

public sealed record ProgramacionCobroRespuesta(
    int Id, string Folio, DateOnly FechaProgramacion, EstadoProgramacionCobro Estado, decimal MontoTotal);

public sealed record SolicitudAplicacionCobro(int DocumentoCobroId, decimal MontoAplicado);

public sealed record SolicitudCobroCliente(
    int ClienteId,
    int? ProgramacionCobroId,
    [Required, MaxLength(50)] string Folio,
    DateOnly FechaCobro,
    decimal Monto,
    [MaxLength(100)] string? ReferenciaBancaria,
    [MaxLength(36)] string? ComplementoPagoUuid,
    [Required, MinLength(1)] IReadOnlyList<SolicitudAplicacionCobro> Aplicaciones);

public sealed record CobroClienteRespuesta(int Id, string Folio, DateOnly FechaCobro, decimal Monto, string? ReferenciaBancaria, string? ComplementoPagoUuid);

public sealed record EstadoCuentaCxcRespuesta(
    int ClienteId, string RazonSocial, decimal SaldoTotal, IReadOnlyList<DocumentoCobroRespuesta> Documentos);
