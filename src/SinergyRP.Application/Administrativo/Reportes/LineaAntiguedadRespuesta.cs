namespace SinergyRP.Application.Administrativo.Reportes;

public sealed record LineaAntiguedadRespuesta(
    int DocumentoId, string Folio, string Tercero, DateOnly FechaDocumento, DateOnly? FechaVencimiento,
    decimal Total, decimal Saldo, int Dias, string Rango);
