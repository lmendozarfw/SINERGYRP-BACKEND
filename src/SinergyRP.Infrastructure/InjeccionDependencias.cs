using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SinergyRP.Infrastructure.Security;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Seguridad;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;
using SinergyRP.Infrastructure.Persistencia.Semillas;
using SinergyRP.Application.Administrativo.Cxc;
using SinergyRP.Application.Administrativo.Cxp;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Autenticacion;
using SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Tesoreria;
using System.Reflection;
using SinergyRP.Infrastructure.Repositorios;

namespace SinergyRP.Infrastructure;

public static class InjeccionDependencias
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());
        services.Configure<OpcionesSemilla>(configuration.GetSection(OpcionesSemilla.CON_NOMBRE_SECCION));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IGeneradorJWT, GeneradorJWT>();
        services.AddScoped<IGeneradorTokensRenovacion, GeneradorTokensRenovacion>();
        services.AddScoped<IHasheadorDeContrasenas, HasheadorDeContrasenas>();
        services.AddScoped<IRepositorioAutenticacion, RepositorioAutenticacion>();
        services.AddScoped<IServicioAutenticacion, ServicioAutenticacion>();
        services.AddScoped<IRepositorioCxp, RepositorioCxp>();
        services.AddScoped<IServicioCxp, ServicioCxp>();
        services.AddScoped<IRepositorioCxc, RepositorioCxc>();
        services.AddScoped<IServicioCxc, ServicioCxc>();
        // Agregar servicios separados para mayor escalabilidad y mejor visualización del código
        services.AddScoped<IMonedaRepositorio, RepositorioMoneda>();
        services.AddScoped<ITipoCambioRepositorio, TipoCambioRepositorio>();


        // Seeders
        Assembly assembly = typeof(InjeccionDependencias).Assembly;
        services.Scan(
            scan => scan.FromAssemblies(assembly)
                        .AddClasses(classes => classes.AssignableTo<ISemilla>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );
        services.AddScoped<SemillaBase>();
        return services;
    }
}