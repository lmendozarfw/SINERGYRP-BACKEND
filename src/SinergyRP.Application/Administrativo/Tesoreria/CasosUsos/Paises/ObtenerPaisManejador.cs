using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ObtenerPaisComando(int Id) : ISolicitud<ResultadoOperacion<PaisDto>>;

public sealed class ObtenerPaisManejador(IPaisRepositorio repositorio) : IManejadorSolicitud<ObtenerPaisComando, ResultadoOperacion<PaisDto>>
{
    public async Task<ResultadoOperacion<PaisDto>> Ejecutar(ObtenerPaisComando solicitud, CancellationToken ct)
    {
        var pais = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return pais is null
            ? ResultadoOperacion<PaisDto>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.")
            : ResultadoOperacion<PaisDto>.Ok(new PaisDto(pais.Id, pais.Codigo, pais.Nombre, pais.CodigoMoneda));
    }
}
