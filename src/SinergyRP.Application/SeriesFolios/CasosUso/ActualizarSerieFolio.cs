using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Enumeraciones;

namespace SinergyRP.Application.SeriesFolios.CasosUso;

public sealed record ActualizarSerieFolioSolicitud(
    int Id,
    int IdUnidadNegocio,
    TipoDocumentoSerieFolio TipoDocumento,
    string Serie
);

public sealed record ActualizarSerieFolioComando(
    ContextoOperacion Contexto,
    int Id,
    int IdUnidadNegocio,
    TipoDocumentoSerieFolio TipoDocumento,
    string Serie
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarSerieFolioManejador(
    ISerieFolioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<ActualizarSerieFolioComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarSerieFolioComando solicitud, CancellationToken ct)
    {
        var serieFolio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (serieFolio is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Serie no encontrada.");
        }
        serieFolio.Actualizar(
            solicitud.IdUnidadNegocio,
            solicitud.TipoDocumento,
            solicitud.Serie
        );
        await repositorio.ActualizarAsync(serieFolio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(serieFolio.Id);
    }
}