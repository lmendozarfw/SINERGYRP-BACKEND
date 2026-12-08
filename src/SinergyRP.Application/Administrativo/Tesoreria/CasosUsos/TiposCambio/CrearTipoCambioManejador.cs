using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed record CrearTipoCambioSolicitud(
    int IdMonedaOrigen,
    int IdMonedaDestino,
    DateOnly Fecha,
    decimal TipoCambio,
    string? Fuente
);

public record CrearTipoCambiocomando(
    ContextoOperacion Contexto,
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
        var ctx = solicitud.Contexto;
        if (await repositorio.ExistePorMonedaIdOrigenIdDestino(ctx.OrganizacionId, solicitud.IdMonedaOrigen, solicitud.IdMonedaDestino))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un tipo de cambio con los mismo parámetros.");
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
            return Resultado<int>.Ok(tipoCambio.Id);
        } catch (Exception ex)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }
}