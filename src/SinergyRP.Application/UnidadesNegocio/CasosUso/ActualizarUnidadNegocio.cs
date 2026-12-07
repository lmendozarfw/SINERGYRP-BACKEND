using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.UnidadesNegocio.CasosUso;

public sealed record ActualizarUnidadNegocioSolicitud(int Id, string Codigo, string Nombre);

public sealed record ActualizarUnidadNegocioComando(
    ContextoOperacion Contexto,
    ActualizarUnidadNegocioSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class ActualizarUnidadNegocioManejador(
    IUnidadNegocioRepositorio repositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarUnidadNegocioComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(ActualizarUnidadNegocioComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;

        var unidadNegocio = await repositorio.ObtenerPorIdAsync(datos.Id, ctx.OrganizacionId, ct);
        if (unidadNegocio is null)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Unidad de negocio no encontrada.");
        }

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, datos.Id, ct))
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe una unidad de negocio con ese código en la organización.");
        }

        unidadNegocio.Actualizar(codigo, datos.Nombre, ctx.UsuarioId);
        await repositorio.ActualizarAsync(unidadNegocio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(unidadNegocio.Id);
    }
}
