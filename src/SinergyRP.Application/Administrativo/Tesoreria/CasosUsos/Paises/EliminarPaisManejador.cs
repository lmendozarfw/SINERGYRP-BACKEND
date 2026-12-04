using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record EliminarPaisComando(int Id) : ISolicitud<ResultadoOperacion<int>>;

public sealed class EliminarPaisManejador(IPaisRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarPaisComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(EliminarPaisComando solicitud, CancellationToken ct)
    {
        var pais = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (pais is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        await repositorio.EliminarAsync(pais, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(pais.Id);
    }
}
