public record TipoCambioRespuesta(
    int Id, 
    int IdMonedaOrigen, 
    int IdMonedaDestino, 
    string MonedaOrigen, 
    string MonedaDestino, 
    DateOnly Fecha, 
    Decimal TipoCambio
);