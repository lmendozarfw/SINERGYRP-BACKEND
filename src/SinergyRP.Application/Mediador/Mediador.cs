using Microsoft.Extensions.DependencyInjection;

namespace SinergyRP.Application.Mediador;

public sealed class Mediador(IServiceProvider serviceProvider) : IMediador
{
    public Task<TRespuesta> Enviar<TRespuesta>(ISolicitud<TRespuesta> solicitud, CancellationToken cancellationToken = default)
    {
        var tipoManejador = typeof(IManejadorSolicitud<,>).MakeGenericType(solicitud.GetType(), typeof(TRespuesta));
        var manejador = serviceProvider.GetService(tipoManejador);
        if (manejador is null)
            throw new InvalidOperationException(
                $"No se encontró un manejador para {solicitud.GetType().Name} con respuesta {typeof(TRespuesta).Name}.");

        var ejecutar = tipoManejador.GetMethod(
            nameof(IManejadorSolicitud<ISolicitud<TRespuesta>, TRespuesta>.Ejecutar))!;
        return (Task<TRespuesta>)ejecutar.Invoke(manejador, [solicitud, cancellationToken])!;
    }
}
