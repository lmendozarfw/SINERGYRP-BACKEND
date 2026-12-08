using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Enumeraciones;

namespace SinergyRP.Application.SeriesFolios.CasosUso;

public sealed record ObtenerSiguienteSerieFolioConsulta(
    ContextoOperacion Contexto,
    int IdUnidadNegocio,
    TipoDocumentoSerieFolio Tipodocumento,
    string Serie
) : ISolicitud<ResultadoOperacion<SiguienteSerieFolioDto>>;

public sealed class ObtenerSiguienteSerieFolioManejador(
    ISerieFolioRepositorio repositorio,
    IUnitOfWork unitOfWork
): IManejadorSolicitud<ObtenerSiguienteSerieFolioConsulta, ResultadoOperacion<SiguienteSerieFolioDto>>
{
    public async Task<ResultadoOperacion<SiguienteSerieFolioDto>> Ejecutar(ObtenerSiguienteSerieFolioConsulta solicitud, CancellationToken ct)
    {
        var seriefolio = await repositorio.ObtenerPorSerieYTipoDocumento(solicitud.Tipodocumento, solicitud.Serie);
        if (seriefolio is null)
        {
            return ResultadoOperacion<SiguienteSerieFolioDto>.Falla(ErrorOperacion.NoEncontrado, "La serie no se ha encontrado.");
        }
        var siguienteFolio = seriefolio.ObtenerFolio();
        await repositorio.ActualizarAsync(seriefolio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<SiguienteSerieFolioDto>.Ok(
            new SiguienteSerieFolioDto(seriefolio.Serie, siguienteFolio)
        );
    }
}