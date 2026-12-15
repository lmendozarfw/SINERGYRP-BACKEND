namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;

public record TipoCambioDto(
    int Id, 
    int IdMonedaOrigen, 
    int IdMonedaDestino, 
    string MonedaOrigen, 
    string MonedaDestino, 
    DateOnly Fecha, 
    decimal TipoCambio,
    string? Fuente
);

public sealed record TipoCambioSelectorDto(
    int Id, 
    string MonedaOrigen, 
    string MonedaDestino, 
    DateOnly Fecha, 
    decimal TipoCambio
);