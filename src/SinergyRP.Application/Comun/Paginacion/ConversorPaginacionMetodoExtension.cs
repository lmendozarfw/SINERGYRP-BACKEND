namespace SinergyRP.Application.Comun.Paginacion;

public static class ConversorPaginacionMetodoExtension
{
    public static IResultadoPaginado<TDestino> Mapear<TOrigen, TDestino>(
        this IResultadoPaginado<TOrigen> resultado,
        Func<TOrigen, TDestino> convertir)
    {
        return new ResultadoPaginado<TDestino>(
            resultado.Elementos.Select(convertir).ToList(),
            resultado.PaginaActual,
            resultado.NumeroRegistros,
            resultado.TotalRegistros,
            resultado.TotalPaginas
        );
    }
}
