using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.UnidadesNegocio.CasosUso;

public sealed record UnidadNegocioDto(
    int Id,
    int IdOrganizacion,
    string Codigo,
    string Nombre,
    bool Activo,
    DateTime FechaCreacion,
    DateTime? FechaActualizacion)
{
    public static UnidadNegocioDto Desde(UnidadNegocio unidadNegocio) => new(
        unidadNegocio.Id,
        unidadNegocio.IdOrganizacion,
        unidadNegocio.Codigo,
        unidadNegocio.Nombre,
        unidadNegocio.Activo,
        unidadNegocio.FechaCreacion,
        unidadNegocio.FechaActualizacion);
}

public sealed record UnidadNegocioSelectorDto(
    int Id,
    string Nombre
);