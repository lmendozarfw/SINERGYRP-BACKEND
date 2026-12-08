using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ObtenerPaisComando(int Id) : ISolicitud<Resultado<PaisDto>>;

public sealed class ObtenerPaisManejador(IPaisRepositorio repositorio) : IManejadorSolicitud<ObtenerPaisComando, Resultado<PaisDto>>
{
    public async Task<Resultado<PaisDto>> Ejecutar(ObtenerPaisComando solicitud, CancellationToken ct)
    {
        var pais = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return pais is null
            ? Resultado<PaisDto>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.")
            : Resultado<PaisDto>.Ok(new PaisDto(pais.Id, pais.Codigo, pais.Nombre));
    }
}
