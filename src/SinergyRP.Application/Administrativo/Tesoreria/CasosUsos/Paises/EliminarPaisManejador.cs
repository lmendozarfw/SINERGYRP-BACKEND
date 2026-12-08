using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record EliminarPaisComando(int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarPaisManejador(IPaisRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarPaisComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarPaisComando solicitud, CancellationToken ct)
    {
        var pais = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (pais is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        await repositorio.EliminarAsync(pais, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(pais.Id);
    }
}
