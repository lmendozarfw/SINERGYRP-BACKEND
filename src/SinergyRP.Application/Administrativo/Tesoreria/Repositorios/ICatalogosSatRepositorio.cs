using System.Text.Json.Serialization;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public sealed record CatalogoSatSelectorDto(int Id, string Codigo, string Descripcion);

public sealed record EntradaCatalogoSat(
    string Codigo,
    string Descripcion,
    bool Activo,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Nombre,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? PersonaFisica,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? PersonaMoral,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? InicioVigencia,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? FinVigencia);

public enum CatalogoSat
{
    FormasPago,
    MetodosPago,
    UsosCfdi,
    UnidadesMedida,
    ProductosServicios,
    TiposRelacion,
    RegimenesFiscales
}

public interface ICatalogosSatRepositorio
{
    Task<ICollection<CatalogoSatSelectorDto>> ObtenerParaSelectorAsync(CatalogoSat catalogo, CancellationToken cancellationToken);

    Task<IResultadoPaginado<EntradaCatalogoSat>> ObtenerAsync(
        CatalogoSat catalogo,
        PaginacionDto paginacion,
        string? busqueda,
        bool soloActivos,
        CancellationToken cancellationToken);
}
