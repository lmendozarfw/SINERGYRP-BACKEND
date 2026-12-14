using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;

public record EliminarTipoCambiocomando(
    int Id
) : ISolicitud<Resultado<int>>;

public sealed class EliminarTipoCambioManejador(
    ITipoCambioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<EliminarTipoCambiocomando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarTipoCambiocomando solicitud, CancellationToken ct)
    {
        var tipoCambio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (tipoCambio is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Tipo de cambio no encontrado.");
        }
        await repositorio.EliminarAsync(tipoCambio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(tipoCambio.Id);
    }
}
