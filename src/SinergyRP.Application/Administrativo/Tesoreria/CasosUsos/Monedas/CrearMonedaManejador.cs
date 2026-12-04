using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Decoradores.Seguridad;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

// [RequierePermisos("clientes.leer")]
public sealed record CrearMonedaComando(
    ContextoOperacion Contexto,
    CrearMonedaSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;


public sealed class CrearMonedaManejador(IMonedaRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearMonedaComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearMonedaComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var codigo = solicitud.Solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, ct))
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe una moneda con ese código.");
        }
        var moneda = new Moneda(
                ctx.OrganizacionId,
                codigo,
                solicitud.Solicitud.Nombre,
                solicitud.Solicitud.Decimales,
                ctx.UsuarioId
        );
        repositorio.Agregar(moneda);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(moneda.Id);
    }
}
