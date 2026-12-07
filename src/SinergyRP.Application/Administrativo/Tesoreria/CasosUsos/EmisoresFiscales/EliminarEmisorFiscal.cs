using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record EliminarEmisorFiscalComando(
    ContextoOperacion Contexto,
    int Id) : ISolicitud<ResultadoOperacion<int>>;

public sealed class EliminarEmisorFiscalManejador(
    IEmisorFiscalRepositorio repositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarEmisorFiscalComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(EliminarEmisorFiscalComando solicitud, CancellationToken ct)
    {
        var emisorFiscal = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        if (emisorFiscal is null)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Emisor fiscal no encontrado.");
        }

        emisorFiscal.Desactivar();
        await repositorio.ActualizarAsync(emisorFiscal, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(emisorFiscal.Id);
    }
}
