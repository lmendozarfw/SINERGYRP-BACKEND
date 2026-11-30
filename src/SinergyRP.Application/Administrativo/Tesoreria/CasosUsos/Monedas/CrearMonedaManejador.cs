using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record CrearMonedaComando(
    ContextoOperacion Contexto,
    CrearMonedaSolicitud Solicitud) : ISolicitud<ResultadoOperacion<MonedaRespuesta>>;


public sealed class CrearMonedaManejador(IMonedaRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearMonedaComando, ResultadoOperacion<MonedaRespuesta>>
{
    public async Task<ResultadoOperacion<MonedaRespuesta>> Ejecutar(CrearMonedaComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var codigo = solicitud.Solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, ct))
        {
            return ResultadoOperacion<MonedaRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una moneda con ese código.");
        }
        try
        {
            var moneda = new Moneda(
                ctx.OrganizacionId,
                codigo,
                solicitud.Solicitud.Nombre,
                solicitud.Solicitud.Decimales,
                ctx.UsuarioId
            );
            repositorio.Agregar(moneda);
            await unitOfWork.SaveChangesAsync(ct);
            return ResultadoOperacion<MonedaRespuesta>.Ok(Mapa(moneda));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<MonedaRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static MonedaRespuesta Mapa(Moneda moneda) => new(moneda.Id, moneda.Codigo, moneda.Nombre, moneda.Decimales, moneda.Activo);
}
