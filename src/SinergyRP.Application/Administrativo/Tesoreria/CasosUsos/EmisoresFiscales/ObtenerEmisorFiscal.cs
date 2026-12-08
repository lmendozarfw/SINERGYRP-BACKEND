using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record ObtenerEmisorFiscalConsulta(
    ContextoOperacion Contexto,
    int Id
) : ISolicitud<Resultado<EmisorFiscalDto>>;

public sealed class ObtenerEmisorFiscalManejador(
    IEmisorFiscalRepositorio repositorio) : IManejadorSolicitud<ObtenerEmisorFiscalConsulta, Resultado<EmisorFiscalDto>>
{
    public async Task<Resultado<EmisorFiscalDto>> Ejecutar(ObtenerEmisorFiscalConsulta solicitud, CancellationToken ct)
    {
        var emisorFiscal = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        return emisorFiscal is null
            ? Resultado<EmisorFiscalDto>.Falla(ErrorOperacion.NoEncontrado, "Emisor fiscal no encontrado.")
            : Resultado<EmisorFiscalDto>.Ok(EmisorFiscalDto.Desde(emisorFiscal));
    }
}
