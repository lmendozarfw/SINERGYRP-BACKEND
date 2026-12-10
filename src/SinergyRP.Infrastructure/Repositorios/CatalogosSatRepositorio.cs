using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public sealed class CatalogosSatRepositorio(ApplicationDbContext context) : ICatalogosSatRepositorio
{
    private const int MaximoRegistros = 500;

    public async Task<ICollection<CatalogoSatSelectorDto>> ObtenerParaSelectorAsync(CatalogoSat catalogo, CancellationToken cancellationToken)
    {
        IQueryable<CatalogoSatSelectorDto> consulta = catalogo switch
        {
            CatalogoSat.FormasPago => context.FormasPagoSat.AsNoTracking()
                .Where(x => x.FechaEliminacion == null && x.Activo)
                .OrderBy(x => x.Codigo)
                .Select(x => new CatalogoSatSelectorDto(x.Id, x.Codigo, x.Descripcion)),
            CatalogoSat.MetodosPago => context.MetodosPagoSat.AsNoTracking()
                .Where(x => x.FechaEliminacion == null && x.Activo)
                .OrderBy(x => x.Codigo)
                .Select(x => new CatalogoSatSelectorDto(x.Id, x.Codigo, x.Descripcion)),
            CatalogoSat.UsosCfdi => context.UsosCfdiSat.AsNoTracking()
                .Where(x => x.FechaEliminacion == null && x.Activo)
                .OrderBy(x => x.Codigo)
                .Select(x => new CatalogoSatSelectorDto(x.Id, x.Codigo, x.Descripcion)),
            CatalogoSat.UnidadesMedida => context.UnidadesMedidaSat.AsNoTracking()
                .Where(x => x.FechaEliminacion == null && x.Activo)
                .OrderBy(x => x.Codigo)
                .Select(x => new CatalogoSatSelectorDto(x.Id, x.Codigo, x.Descripcion)),
            CatalogoSat.ProductosServicios => context.ProductosServiciosSat.AsNoTracking()
                .Where(x => x.FechaEliminacion == null && x.Activo)
                .OrderBy(x => x.Codigo)
                .Select(x => new CatalogoSatSelectorDto(x.Id, x.Codigo, x.Descripcion)),
            CatalogoSat.TiposRelacion => context.TiposRelacionCfdiSat.AsNoTracking()
                .Where(x => x.FechaEliminacion == null && x.Activo)
                .OrderBy(x => x.Codigo)
                .Select(x => new CatalogoSatSelectorDto(x.Id, x.Codigo, x.Descripcion)),
            CatalogoSat.RegimenesFiscales => context.RegimenesFiscales.AsNoTracking()
                .Where(x => x.FechaEliminacion == null && x.Activo)
                .OrderBy(x => x.Codigo)
                .Select(x => new CatalogoSatSelectorDto(x.Id, x.Codigo, x.Descripcion)),
            _ => throw new ArgumentOutOfRangeException(nameof(catalogo))
        };

        return await consulta.ToListAsync(cancellationToken);
    }

    public Task<IResultadoPaginado<EntradaCatalogoSat>> ObtenerAsync(
        CatalogoSat catalogo,
        PaginacionDto paginacion,
        string? busqueda,
        bool soloActivos,
        CancellationToken cancellationToken)
    {
        var patron = string.IsNullOrWhiteSpace(busqueda) ? null : $"%{busqueda.Trim()}%";
        IQueryable<EntradaCatalogoSat> consulta = catalogo switch
        {
            CatalogoSat.FormasPago => Listar(
                context.FormasPagoSat, soloActivos, patron,
                x => new EntradaCatalogoSat(x.Codigo, x.Descripcion, x.Activo, null, null, null, null, null)),
            CatalogoSat.MetodosPago => Listar(
                context.MetodosPagoSat, soloActivos, patron,
                x => new EntradaCatalogoSat(x.Codigo, x.Descripcion, x.Activo, null, null, null, null, null)),
            CatalogoSat.UsosCfdi => Listar(
                context.UsosCfdiSat, soloActivos, patron,
                x => new EntradaCatalogoSat(x.Codigo, x.Descripcion, x.Activo, null, x.AplicaPersonaFisica, x.AplicaPersonaMoral, null, null)),
            CatalogoSat.UnidadesMedida => ListarUnidades(soloActivos, patron),
            CatalogoSat.ProductosServicios => Listar(
                context.ProductosServiciosSat, soloActivos, patron,
                x => new EntradaCatalogoSat(x.Codigo, x.Descripcion, x.Activo, null, null, null, x.FechaInicioVigencia, x.FechaFinVigencia)),
            CatalogoSat.TiposRelacion => Listar(
                context.TiposRelacionCfdiSat, soloActivos, patron,
                x => new EntradaCatalogoSat(x.Codigo, x.Descripcion, x.Activo, null, null, null, null, null)),
            CatalogoSat.RegimenesFiscales => Listar(
                context.RegimenesFiscales, soloActivos, patron,
                x => new EntradaCatalogoSat(x.Codigo, x.Descripcion, x.Activo, null, x.AplicaPersonaFisica, x.AplicaPersonaMoral, null, null)),
            _ => throw new ArgumentOutOfRangeException(nameof(catalogo))
        };

        return consulta.Paginar(Normalizar(paginacion), cancellationToken);
    }

    private static IQueryable<EntradaCatalogoSat> Listar<T>(
        IQueryable<T> origen,
        bool soloActivos,
        string? patron,
        System.Linq.Expressions.Expression<Func<T, EntradaCatalogoSat>> mapa)
        where T : class
    {
        var consulta = origen.Where(x => EF.Property<DateTime?>(x, "FechaEliminacion") == null);
        if (soloActivos)
            consulta = consulta.Where(x => EF.Property<bool>(x, "Activo"));
        if (patron is not null)
        {
            consulta = consulta.Where(x =>
                EF.Functions.ILike(EF.Property<string>(x, "Codigo"), patron) ||
                EF.Functions.ILike(EF.Property<string>(x, "Descripcion"), patron));
        }

        return consulta.OrderBy(x => EF.Property<string>(x, "Codigo")).Select(mapa);
    }

    private IQueryable<EntradaCatalogoSat> ListarUnidades(bool soloActivos, string? patron)
    {
        var consulta = context.UnidadesMedidaSat.AsNoTracking()
            .Where(x => x.FechaEliminacion == null);
        if (soloActivos)
            consulta = consulta.Where(x => x.Activo);
        if (patron is not null)
        {
            consulta = consulta.Where(x =>
                EF.Functions.ILike(x.Codigo, patron) ||
                EF.Functions.ILike(x.Descripcion, patron) ||
                (x.Nombre != null && EF.Functions.ILike(x.Nombre, patron)));
        }

        return consulta.OrderBy(x => x.Codigo)
            .Select(x => new EntradaCatalogoSat(x.Codigo, x.Descripcion, x.Activo, x.Nombre, null, null, x.FechaInicioVigencia, x.FechaFinVigencia));
    }

    private static PaginacionDto Normalizar(PaginacionDto paginacion)
    {
        var pagina = paginacion.NumeroPagina < 1 ? 1 : paginacion.NumeroPagina;
        var registros = paginacion.NumeroRegistros < 1 ? 20 : Math.Min(paginacion.NumeroRegistros, MaximoRegistros);
        return new PaginacionDto(pagina, registros);
    }
}
