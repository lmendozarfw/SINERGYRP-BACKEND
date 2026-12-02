using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Comun.Paginacion;

namespace SinergyRP.Infrastructure.Paginacion;

public static class PaginacionMetodoExtension
{
    public static async Task<IResultadoPaginado<T>> Paginar<T>(this IQueryable<T> solicitud, PaginacionDto paginacion, CancellationToken ct)
    {
        var skip = (paginacion.NumeroPagina - 1) * paginacion.NumeroRegistros;

        var elementos = await solicitud
            .Skip(skip)
            .Take(paginacion.NumeroRegistros)
            .ToListAsync(ct);
        
        var totalRegistros = await solicitud.CountAsync();
        var totalPaginas = (int)Math.Ceiling((decimal)(totalRegistros / paginacion.NumeroRegistros));

        return new ResultadoPaginado<T>(
            elementos,
            paginacion.NumeroPagina,
            paginacion.NumeroRegistros,
            totalRegistros,
            totalPaginas
        );
    }
}