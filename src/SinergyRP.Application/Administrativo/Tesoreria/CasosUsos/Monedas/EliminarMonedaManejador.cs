using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record EliminarMonedaComando(ContextoOperacion Contexto, int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarMonedaManejador(IMonedaRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarMonedaComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarMonedaComando solicitud, CancellationToken ct)
    {
        var moneda = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        if (moneda is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.");
        }

        await repositorio.EliminarAsync(moneda, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(moneda.Id);
    }
}
