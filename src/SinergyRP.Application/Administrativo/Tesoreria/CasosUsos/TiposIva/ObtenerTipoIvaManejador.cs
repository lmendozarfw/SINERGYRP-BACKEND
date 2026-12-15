using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;

public sealed record ObtenerTipoIvaConsulta(int Id) : ISolicitud<Resultado<TipoIvaDto>>;

public sealed class ObtenerTipoIvaManejador(ITipoIvaRepositorio repositorio) : IManejadorSolicitud<ObtenerTipoIvaConsulta, Resultado<TipoIvaDto>>
{
    public async Task<Resultado<TipoIvaDto>> Ejecutar(ObtenerTipoIvaConsulta solicitud, CancellationToken ct)
    {
        var tipoIva = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return tipoIva is null
            ? Resultado<TipoIvaDto>.Falla(ErrorOperacion.NoEncontrado, "Tipo de iva no encontrado.")
            : Resultado<TipoIvaDto>.Ok(new TipoIvaDto(
                tipoIva.Id,
                tipoIva.Codigo,
                tipoIva.Nombre,
                tipoIva.Tasa
            ));
    }
}
