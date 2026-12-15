using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ObtenerTipoCambioConsulta(int Id) : ISolicitud<Resultado<TipoCambioDto>>;

public sealed class ObtenerTipoCambioManejador(ITipoCambioRepositorio repositorio) : IManejadorSolicitud<ObtenerTipoCambioConsulta, Resultado<TipoCambioDto>>
{
    public async Task<Resultado<TipoCambioDto>> Ejecutar(ObtenerTipoCambioConsulta solicitud, CancellationToken ct)
    {
        var tipoCambio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return tipoCambio is null
            ? Resultado<TipoCambioDto>.Falla(ErrorOperacion.NoEncontrado, "Tipo de cambio no encontrado.")
            : Resultado<TipoCambioDto>.Ok(new TipoCambioDto(
                tipoCambio.Id,
                tipoCambio.IdMonedaOrigen,
                tipoCambio.IdMonedaDestino,
                tipoCambio.MonedaOrigen.Nombre,
                tipoCambio.MonedaDestino.Nombre,
                tipoCambio.Fecha,
                tipoCambio.Valor,
                tipoCambio.Fuente
            ));
    }
}
