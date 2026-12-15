namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;

public record TipoIvaDto(
    int Id, 
    string Codigo,
    string Nombre,
    decimal Tasa
);

public sealed record TipoIvaSelectorDto(
    int Id, 
    string Nombre
);