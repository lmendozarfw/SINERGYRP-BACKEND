using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Documentos;

public sealed record DocumentoCobroRespuesta(
    int Id, int ClienteId, TipoDocumentoCobro TipoDocumento, string Uuid, string Folio,
    DateOnly FechaDocumento, DateOnly? FechaVencimiento, decimal Total, decimal SaldoPendiente, EstadoDocumentoCobro Estado);
