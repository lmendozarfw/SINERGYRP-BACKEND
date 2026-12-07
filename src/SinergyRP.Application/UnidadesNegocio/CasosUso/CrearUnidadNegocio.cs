using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.UnidadesNegocio.CasosUso;

public sealed record CrearUnidadNegocioSolicitud(string Codigo, string Nombre);

public sealed record CrearUnidadNegocioComando(
    ContextoOperacion Contexto,
    CrearUnidadNegocioSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class CrearUnidadNegocioManejador(
    IUnidadNegocioRepositorio repositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearUnidadNegocioComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearUnidadNegocioComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var codigo = solicitud.Solicitud.Codigo.Trim().ToUpperInvariant();

        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, ct))
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe una unidad de negocio con ese código en la organización.");
        }

        var unidadNegocio = new UnidadNegocio(
            ctx.OrganizacionId,
            codigo,
            solicitud.Solicitud.Nombre,
            ctx.UsuarioId);

        repositorio.Agregar(unidadNegocio);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(unidadNegocio.Id);
    }
}
