using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;

public sealed record ActualizarTipoCambioSolicitud(
    int IdMonedaOrigen,
    int IdMonedaDestino,
    DateOnly Fecha,
    decimal TipoCambio,
    string? Fuente
);

public record ActualizarTipoCambiocomando(
    int Id,
    int IdMonedaOrigen,
    int IdMonedaDestino,
    DateOnly Fecha,
    decimal TipoCambio,
    string? Fuente
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarTipoCambioManejador(
    ITipoCambioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<ActualizarTipoCambiocomando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarTipoCambiocomando solicitud, CancellationToken ct)
    {
        if (solicitud.IdMonedaOrigen == solicitud.IdMonedaDestino)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La moneda origen debe ser diferente a la moneda destino.");
        }
        var tipoCambio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (tipoCambio is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado el tipo de cambio.");
        }
        tipoCambio.Actualizar(solicitud.IdMonedaOrigen,
                solicitud.IdMonedaDestino,
                solicitud.Fecha,
                solicitud.TipoCambio,
                solicitud.Fuente
            );
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(tipoCambio.Id);
    }
}
