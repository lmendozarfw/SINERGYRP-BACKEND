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
    int IdUnidadNegocio,
    TipoDocumentoSerieFolio TipoDocumento,
    string Serie,
    int SiguienteFolio
) : ISolicitud<Resultado<int>>;

public sealed class CrearSeriefolioManejador(
    ISerieFolioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CrearSerieFolioComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearSerieFolioComando solicitud, CancellationToken ct)
    {
        if (await repositorio.ExisteSeriePorUnidadNegocio(solicitud.IdUnidadNegocio, solicitud.Serie, ct))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe una serie con ese nombre en la unidad de negocio.");
        }
        var serie = new SerieFolio(
            solicitud.IdUnidadNegocio,
            solicitud.TipoDocumento,
            solicitud.Serie,
            solicitud.SiguienteFolio
        );
        await repositorio.AgregarAsync(serie, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(serie.Id);
    }
}