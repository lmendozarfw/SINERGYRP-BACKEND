using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record ObtenerEmisorFiscalConsulta(
    ContextoOperacion Contexto,
    int Id) : ISolicitud<ResultadoOperacion<EmisorFiscalDto>>;

public sealed class ObtenerEmisorFiscalManejador(
    IEmisorFiscalRepositorio repositorio) : IManejadorSolicitud<ObtenerEmisorFiscalConsulta, ResultadoOperacion<EmisorFiscalDto>>
{
    public async Task<ResultadoOperacion<EmisorFiscalDto>> Ejecutar(ObtenerEmisorFiscalConsulta solicitud, CancellationToken ct)
    {
        var emisorFiscal = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        return emisorFiscal is null
            ? ResultadoOperacion<EmisorFiscalDto>.Falla(ErrorOperacion.NoEncontrado, "Emisor fiscal no encontrado.")
            : ResultadoOperacion<EmisorFiscalDto>.Ok(EmisorFiscalDto.Desde(emisorFiscal));
    }
}
