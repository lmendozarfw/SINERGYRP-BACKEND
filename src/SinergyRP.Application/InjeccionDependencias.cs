using Microsoft.Extensions.DependencyInjection;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;
using SinergyRP.Application.Mediador;
using MediadorConcreto = SinergyRP.Application.Mediador.Mediador;
using System.Reflection;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Decoradores.Seguridad;


namespace SinergyRP.Application;

public static class InjeccionDependencias
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        Assembly assembly = typeof(InjeccionDependencias).Assembly;
        services.AddScoped<IMediador, MediadorConcreto>();
        // Registra el comportamiento genérico para cualquier solicitud y respuesta
        services.AddScoped(
            typeof(IComportamientoSolicitud<,>),
            typeof(AutorizacionBehavior<,>)
        );

        // Scrutor extiende IServiceCollection para agregar funcionalidades,
        // ene ste caso nos sirve para poder buscar y registrar automaticamente todas las clases
        // que implementen la interface IManejadorSolicitud<,>
        services.Scan(scan => scan.FromAssemblies(assembly)
        .AddClasses(classes => classes.AssignableTo(typeof(IManejadorSolicitud<,>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime()
        );
        // Ya no será necesario registrar a mano cada manejador de caso de uso
        // services.AddScoped<IManejadorSolicitud<CrearMonedaComando, ResultadoOperacion<MonedaRespuesta>>, CrearMonedaManejador>();
        // services.AddScoped<IManejadorSolicitud<ListarMonedasConsulta, IReadOnlyList<MonedaRespuesta>>, ListarMonedasManejador>();
        return services;
    }
}
