using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Enumeraciones;

namespace SinergyRP.Application.SeriesFolios.CasosUso;

public sealed record ObtenerSiguienteSerieFolioConsulta(
    ContextoOperacion Contexto,
    int IdUnidadNegocio,
    TipoDocumentoSerieFolio Tipodocumento,
    string Serie
) : ISolicitud<Resultado<SiguienteSerieFolioDto>>;

public sealed class ObtenerSiguienteSerieFolioManejador(
    ISerieFolioRepositorio repositorio,
    IUnitOfWork unitOfWork
): IManejadorSolicitud<ObtenerSiguienteSerieFolioConsulta, Resultado<SiguienteSerieFolioDto>>
{
    public async Task<Resultado<SiguienteSerieFolioDto>> Ejecutar(ObtenerSiguienteSerieFolioConsulta solicitud, CancellationToken ct)
    {
        var seriefolio = await repositorio.ObtenerPorSerieYTipoDocumento(solicitud.Tipodocumento, solicitud.Serie);
        if (seriefolio is null)
        {
            return Resultado<SiguienteSerieFolioDto>.Falla(ErrorOperacion.NoEncontrado, "La serie no se ha encontrado.");
        }
        var siguienteFolio = seriefolio.ObtenerFolio();
        await repositorio.ActualizarAsync(seriefolio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<SiguienteSerieFolioDto>.Ok(
            new SiguienteSerieFolioDto(seriefolio.Serie, siguienteFolio)
        );
    }
}