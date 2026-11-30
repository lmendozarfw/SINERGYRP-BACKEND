using Microsoft.Extensions.DependencyInjection;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;
using SinergyRP.Application.Mediador;
using MediadorConcreto = SinergyRP.Application.Mediador.Mediador;

namespace SinergyRP.Application;

public static class InjeccionDependencias
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMediador, MediadorConcreto>();
        services.AddScoped<IManejadorSolicitud<CrearMonedaComando, ResultadoOperacion<MonedaRespuesta>>, CrearMonedaManejador>();
        services.AddScoped<IManejadorSolicitud<ListarMonedasConsulta, IReadOnlyList<MonedaRespuesta>>, ListarMonedasManejador>();
        return services;
    }
}
