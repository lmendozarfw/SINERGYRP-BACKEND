using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SinergyRP.Infrastructure.Security;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Seguridad;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Repositorios.Seguridad;
using SinergyRP.Infrastructure.Persistencia.Repositorios;
using SinergyRP.Infrastructure.Persistencia.Semillas;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Autenticacion;
using SinergyRP.Infrastructure.Repositorios;
using System.Reflection;
using SinergyRP.Application.Decoradores.Seguridad;
using SinergyRP.Infrastructure.Servicios.Banxico;
using SinergyRP.Application.Administrativo.Tesoreria.Servicios;

namespace SinergyRP.Infrastructure;

public static class InjeccionDependencias
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());
        services.Configure<OpcionesSemilla>(configuration.GetSection(OpcionesSemilla.CON_NOMBRE_SECCION));
        services.Configure<OpcionesBanxico>(configuration.GetSection(OpcionesBanxico.CON_NOMBRE_SECCION));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICatalogosSatRepositorio, CatalogosSatRepositorio>();
        services.AddScoped<IGeneradorJWT, GeneradorJWT>();
        services.AddScoped<IGeneradorTokensRenovacion, GeneradorTokensRenovacion>();
        services.AddScoped<IHasheadorDeContrasenas, HasheadorDeContrasenas>();
        services.AddScoped<IRepositorioAutenticacion, RepositorioAutenticacion>();
        services.AddScoped<ISesionRepositorio, SesionRepositorio>();
        services.AddScoped<IServicioAutenticacion, ServicioAutenticacion>();
        services.AddScoped<IUsuarioActual, UsuarioActual>();
        services.AddScoped<IAutorizacionServicio, AutorizacionServicio>();


        services.AddHttpClient<IBanxicoServicio, BanxicoServicio>();

        // Paginacion
        services.AddScoped(
            typeof(IResultadoPaginado<>),
            typeof(ResultadoPaginado<>)
        );

        Assembly assembly = typeof(InjeccionDependencias).Assembly;

        // Un registro por interfaz de repositorio (moneda, CXP y CXC). Cada clase solo implementa su entidad.
        services.Scan(scan => scan.FromAssemblies(assembly)
            .AddClasses(classes => classes.AssignableTo(typeof(IRepositorio<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        // Seeders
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