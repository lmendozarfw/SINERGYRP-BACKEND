using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record EliminarMonedaComando(ContextoOperacion Contexto, int Id) : ISolicitud<ResultadoOperacion<int>>;

public sealed class EliminarMonedaManejador(IMonedaRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarMonedaComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(EliminarMonedaComando solicitud, CancellationToken ct)
    {
        var moneda = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        if (moneda is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.");

        await repositorio.EliminarAsync(moneda, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(moneda.Id);
    }
}
