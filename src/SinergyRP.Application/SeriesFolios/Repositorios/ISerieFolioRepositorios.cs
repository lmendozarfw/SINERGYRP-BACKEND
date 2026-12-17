using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Enumeraciones;

public interface ISerieFolioRepositorio : IRepositorio<SerieFolio>, IRepositorioPaginado<SerieFolio>
{
    Task<bool> ExisteSeriePorUnidadNegocio(int idUnidadNegocio, string serie, CancellationToken cancellationToken);
    Task<SerieFolio?> ObtenerPorSerieYTipoDocumento(TipoDocumento tipoDocumento, string serie);
    Task<SerieFolio?> ObtenerPorTipoDocumento(TipoDocumento tipoDocumento);
}