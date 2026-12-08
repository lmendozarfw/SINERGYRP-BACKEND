using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record EliminarEstadoComando(int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarEstadoManejador(IEstadoRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarEstadoComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarEstadoComando solicitud, CancellationToken ct)
    {
        var estado = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (estado is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");

        await repositorio.EliminarAsync(estado, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(estado.Id);
    }
}
