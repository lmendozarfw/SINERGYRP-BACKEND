using SinergyRP.Domain.Enumeraciones;

public sealed record SerieFolioDto(
    int Id,
    int IdUnidadNegocio,
    string NombreUnidadNegocio,
    TipoDocumento Tipodocumento,
    string Serie,
    int SiguienteFolio,
    bool Activo
);

public sealed record SiguienteSerieFolioDto(string Serie, int Folio);