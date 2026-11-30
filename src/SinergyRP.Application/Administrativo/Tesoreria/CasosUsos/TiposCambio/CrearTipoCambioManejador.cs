using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public record CrearTipoCambiocomando(
    ContextoOperacion Contexto,
    int IdMonedaOrigen,
    int IdMonedaDestino,
    DateOnly Fecha,
    decimal TipoCambio,
    string? Fuente
) : ISolicitud<ResultadoOperacion<int>>;

public sealed class CrearTipoCambioManejador(
    ITipoCambioRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CrearTipoCambiocomando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearTipoCambiocomando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        if (await repositorio.ExistePorMonedaIdOrigenIdDestino(ctx.OrganizacionId, solicitud.IdMonedaOrigen, solicitud.IdMonedaDestino))
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un tipo de cambio con los mismo parámetros.");
        }
        try
        {
            var tipoCambio = new TipoCambio(
                ctx.OrganizacionId,
                solicitud.IdMonedaOrigen,
                solicitud.IdMonedaDestino,
                solicitud.Fecha,
                solicitud.TipoCambio,
                solicitud.Fuente
            );
            await repositorio.AgregarAsync(tipoCambio, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return ResultadoOperacion<int>.Ok(tipoCambio.Id);
        } catch (Exception ex)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }
}