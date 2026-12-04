using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record EliminarEstadoComando(int Id) : ISolicitud<ResultadoOperacion<int>>;

public sealed class EliminarEstadoManejador(IEstadoRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarEstadoComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(EliminarEstadoComando solicitud, CancellationToken ct)
    {
        var estado = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (estado is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");

        await repositorio.EliminarAsync(estado, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(estado.Id);
    }
}
