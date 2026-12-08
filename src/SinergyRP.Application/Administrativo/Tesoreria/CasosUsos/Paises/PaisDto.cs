namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record PaisDto(int Id, string Codigo, string Nombre);

public sealed record PaisSelectorDto(
    int Id,
    string Nombre
);