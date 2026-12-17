using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Domain.Enumeraciones;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class SerieFolioRepositorio(ApplicationDbContext db)
    : RepositorioBase<SerieFolio>(db), ISerieFolioRepositorio
{
    protected override DbSet<SerieFolio> Conjunto => Db.SeriesFolios;

    public Task<bool> ExisteSeriePorUnidadNegocio(
        int idUnidadNegocio,
        string serie,
        CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(
            s => s.IdUnidadNegocio == idUnidadNegocio && s.Serie == serie,
            cancellationToken);

    public Task<SerieFolio?> ObtenerPorSerieYTipoDocumento(TipoDocumento tipoDocumento, string serie) =>
        Conjunto.FirstOrDefaultAsync(s => s.Serie == serie && s.TipoDocumento == tipoDocumento);

    public Task<IResultadoPaginado<SerieFolio>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(
            Conjunto.AsNoTracking()
                .Include(s => s.UnidadNegocio)
                .Where(s => s.UnidadNegocio.IdOrganizacion == contexto.OrganizacionId),
            paginacion,
            cancellationToken);

    public Task<SerieFolio?> ObtenerPorTipoDocumento(TipoDocumento tipoDocumento) => 
        Conjunto.FirstOrDefaultAsync(s => s.TipoDocumento == tipoDocumento);

}
