using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Domain.Enumeraciones;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

public class SerieFolioRepositorio(ApplicationDbContext contexto) : ISerieFolioRepositorio
{
    public Task ActualizarAsync(SerieFolio entidad, CancellationToken cancellationToken)
    {
        contexto.SeriesFolios.Update(entidad);
        return Task.CompletedTask;
    }

    public async Task AgregarAsync(SerieFolio entidad, CancellationToken cancellationToken)
    {
        await contexto.SeriesFolios.AddAsync(entidad);
    }

    public Task EliminarAsync(SerieFolio entidad, CancellationToken cancellationToken)
    {
        contexto.SeriesFolios.Remove(entidad);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        var serie = await contexto.SeriesFolios.FirstOrDefaultAsync(sf => sf.Id == id);
        return serie != null;
    }

    public async Task<bool> ExisteSeriePorUnidadNegocio(int idUnidadNegocio, string serie, CancellationToken cancellationToken)
    {
        var serieFolio = await contexto.SeriesFolios.FirstOrDefaultAsync(s => s.IdUnidadNegocio == idUnidadNegocio && s.Serie == serie);
        return serieFolio != null;
    }

    public async Task<IResultadoPaginado<SerieFolio>> ObtenerAsync(ContextoOperacion ctx, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        var idOrganizacion = ctx.OrganizacionId;
        return await contexto.SeriesFolios
            .AsNoTracking()
            .Include(x => x.UnidadNegocio
            ).Where(sf => sf.UnidadNegocio.IdOrganizacion == idOrganizacion)
            .Paginar(paginacion, cancellationToken);
    }

    public async Task<SerieFolio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return await contexto.SeriesFolios.Where(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<SerieFolio?> ObtenerPorSerieYTipoDocumento(TipoDocumentoSerieFolio tipoDocumento, string serie)
    {
        return await contexto.SeriesFolios.FirstOrDefaultAsync(s => s.Serie == serie && s.TipoDocumento == s.TipoDocumento);
    }
}