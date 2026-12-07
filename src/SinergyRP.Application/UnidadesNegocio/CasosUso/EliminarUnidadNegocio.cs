using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.UnidadesNegocio.CasosUso;

public sealed record EliminarUnidadNegocioComando(
    ContextoOperacion Contexto,
    int Id) : ISolicitud<ResultadoOperacion<int>>;

public sealed class EliminarUnidadNegocioManejador(
    IUnidadNegocioRepositorio repositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarUnidadNegocioComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(EliminarUnidadNegocioComando solicitud, CancellationToken ct)
    {
        var unidadNegocio = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        if (unidadNegocio is null)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Unidad de negocio no encontrada.");
        }

        unidadNegocio.Desactivar(solicitud.Contexto.UsuarioId);
        await repositorio.ActualizarAsync(unidadNegocio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(unidadNegocio.Id);
    }
}
