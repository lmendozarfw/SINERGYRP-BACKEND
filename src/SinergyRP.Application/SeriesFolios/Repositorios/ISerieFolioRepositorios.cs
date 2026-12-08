using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Enumeraciones;

public interface ISerieFolioRepositorio : IRepositorio<SerieFolio>
{
    Task<bool> ExisteSeriePorUnidadNegocio(int idUnidadNegocio, string serie, CancellationToken cancellationToken);
    Task<SerieFolio?> ObtenerPorSerieYTipoDocumento(TipoDocumentoSerieFolio tipoDocumento, string serie);
}