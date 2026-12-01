using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using SinergyRP.Application.Comun.Interfaces;

namespace SinergyRP.Application.Mediador;

public sealed class Mediador(IServiceProvider serviceProvider) : IMediador
{
    public Task<TRespuesta> Enviar<TRespuesta>(ISolicitud<TRespuesta> solicitud, CancellationToken ct = default)
    {
        Type tipoSolicitud = solicitud.GetType(); // CrearMonedaComando, etc..

        // Tipo de respuesta
        Type tipoRespuesta = typeof(TRespuesta);
        // Obtener el manejador correspondiente.
        Type tipoManejador = typeof(IManejadorSolicitud<,>).MakeGenericType(tipoSolicitud, tipoRespuesta); 
        // con typeof dice "dame la informacion de la interface IManejadorSolicitud, sin especificar los tipos genericos."
        // Despues del MakeGenericType tenemos un objeto que represente el tipo: IManejadorSolicitud<CrearClienteComando, ClienteDto>
        var manejador = serviceProvider.GetService(tipoManejador);

        if (manejador is null)
        {
            throw new InvalidOperationException($"No se encontró un manejador para {tipoSolicitud.Name} con respuesta {tipoRespuesta.Name}.");
        }

        MethodInfo metodoEjecutarManejador = 
            tipoManejador.GetMethod(nameof(IManejadorSolicitud<ISolicitud<TRespuesta>, TRespuesta>.Ejecutar)) ?? 
            throw new InvalidOperationException($"El manejador {tipoManejador.Name} no tiene un método Ejecutar válido.");

        // Crear la ejecución del manejador.
        Func<Task<TRespuesta>> siguiente = () =>
            (Task<TRespuesta>)metodoEjecutarManejador.Invoke(
                manejador,
                [solicitud, ct]
            )!;

        // Obtener los comportamientos registrados para esta solicitud.
        var tipoComportamiento = typeof(IComportamientoSolicitud<,>).MakeGenericType(tipoSolicitud, tipoRespuesta);

        var comportamientos = serviceProvider
            .GetServices(tipoComportamiento)
            .Cast<object>()
            .Reverse();

        // Construir la cadena de ejecución.
        foreach (var comportamiento in comportamientos)
        {
            var metodoEjecutarComportamiento = tipoComportamiento.GetMethod(nameof(IComportamientoSolicitud<ISolicitud<TRespuesta>,TRespuesta>.Ejecutar)) ?? throw new InvalidOperationException($"El comportamiento {tipoComportamiento.Name} no tiene un método Ejecutar válido.");

            var siguienteActual = siguiente; // el manejador,
            var comportamientoActual = comportamiento; // autorizacionbehavior

            siguiente = () =>
                (Task<TRespuesta>)metodoEjecutarComportamiento.Invoke(
                    comportamientoActual,
                    [solicitud, siguienteActual, ct])!;
        }

        // Ejecutar toda la cadena.
        return siguiente();
    }
}