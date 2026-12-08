using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Enumeraciones;

namespace SinergyRP.Application.SeriesFolios.CasosUso;

public sealed record CrearSerieFolioSolicitud(
    int IdUnidadNegocio,
    TipoDocumentoSerieFolio TipoDocumento,
    string Serie,
    int SiguienteFolio
);

public sealed record CrearSerieFolioComando(
    ContextoOperacion Contexto,
    CrearSerieFolioSolicitud Solicitud
) : ISolicitud<ResultadoOperacion<int>>;

public sealed class CrearSeriefolioManejador(
    ISerieFolioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CrearSerieFolioComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearSerieFolioComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        if (await repositorio.ExisteSeriePorUnidadNegocio(datos.IdUnidadNegocio, datos.Serie, ct))
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe una serie con ese nombre en la unidad de negocio.");
        }
        var serie = new SerieFolio(
            datos.IdUnidadNegocio,
            datos.TipoDocumento,
            datos.Serie,
            datos.SiguienteFolio
        );
        await repositorio.AgregarAsync(serie, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(serie.Id);
    }
}