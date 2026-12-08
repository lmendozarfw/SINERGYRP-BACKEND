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
    ActualizarSerieFolioSolicitud Solicitud
) : ISolicitud<ResultadoOperacion<int>>;

public sealed class ActualizarSerieFolioManejador(
    ISerieFolioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<ActualizarSerieFolioComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(ActualizarSerieFolioComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        var serieFolio = await repositorio.ObtenerPorIdAsync(datos.Id, ct);
        if (serieFolio is null)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Serie no encontrada.");
        }
        serieFolio.Actualizar(
            datos.IdUnidadNegocio,
            datos.TipoDocumento,
            datos.Serie
        );
        await repositorio.ActualizarAsync(serieFolio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(serieFolio.Id);
    }
}