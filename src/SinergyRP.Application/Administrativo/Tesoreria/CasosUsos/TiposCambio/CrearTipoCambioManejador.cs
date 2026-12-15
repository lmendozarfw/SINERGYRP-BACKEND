using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;

public sealed record CrearTipoCambioSolicitud(
    int IdMonedaOrigen,
    int IdMonedaDestino,
    DateOnly Fecha,
    decimal TipoCambio,
    string? Fuente
);

public record CrearTipoCambiocomando(
    int IdMonedaOrigen,
    int IdMonedaDestino,
    DateOnly Fecha,
    decimal TipoCambio,
    string? Fuente
) : ISolicitud<Resultado<int>>;

public sealed class CrearTipoCambioManejador(
    ITipoCambioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CrearTipoCambiocomando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearTipoCambiocomando solicitud, CancellationToken ct)
    {
        if (solicitud.IdMonedaOrigen == solicitud.IdMonedaDestino)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La moneda origen debe ser diferente a la moneda destino.");
        }
        if (await repositorio.ExistePorMonedaIdOrigenIdDestino(solicitud.IdMonedaOrigen, solicitud.IdMonedaDestino, solicitud.Fecha, ct))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un tipo de cambio para ese par de monedas en la fecha indicada.");
        }
        var tipoCambio = new TipoCambio(
                solicitud.IdMonedaOrigen,
                solicitud.IdMonedaDestino,
                solicitud.Fecha,
                solicitud.TipoCambio,
                solicitud.Fuente
            );
            await repositorio.AgregarAsync(tipoCambio, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return Resultado<int>.Ok(tipoCambio.Id);
    }
}
