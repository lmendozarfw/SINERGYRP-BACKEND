using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;
using SinergyRP.Application.Administrativo.Tesoreria.Servicios;
using SinergyRP.Application.Mediador;

public class TipoCambioWorker(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<TipoCambioWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var ahora = DateTime.Now;
            var proximaEjecucion = DateTime.Today.AddHours(14).AddMinutes(43); // 1:00 pm Baxico publica antes de esta hora.

            if (ahora > proximaEjecucion)
            {
                proximaEjecucion = proximaEjecucion.AddDays(1);
            }

            var delay = proximaEjecucion - ahora;
            await Task.Delay(delay, ct);
            try
            {
                using var scope = serviceScopeFactory.CreateScope();
                var banxicoServicio = scope.ServiceProvider.GetRequiredService<IBanxicoServicio>();
                var mediador = scope.ServiceProvider.GetRequiredService<IMediador>();
                var valores = await banxicoServicio.ObtenerTipoCambioActual(ct);
                await mediador.Enviar(new CrearTipoCambioDesdeApicomando(
                    valores.Valor,
                    valores.Fecha,
                    "MXN",
                    "USD"
                ));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al actualizar el tipo de cambio automáticamente.");
            }
        }
    }
}
