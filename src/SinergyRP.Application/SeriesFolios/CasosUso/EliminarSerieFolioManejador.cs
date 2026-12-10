using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

public sealed record EliminarSerieFolioSolicitud(int Id);

public sealed record EliminarSerieFolioComando(int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarSerieFolioManejador(
    ISerieFolioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<EliminarSerieFolioComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarSerieFolioComando solicitud, CancellationToken ct)
    {
        var serie = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (serie is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Serie no encontrada.");
        }
        await repositorio.EliminarAsync(serie, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(serie.Id);
    }
}