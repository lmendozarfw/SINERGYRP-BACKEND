public sealed record CrearTipoCambioSolicitud(
    int IdMonedaOrigen,
    int IdMonedaDestino,
    DateOnly Fecha,
    decimal TipoCambio,
    string? Fuente
);