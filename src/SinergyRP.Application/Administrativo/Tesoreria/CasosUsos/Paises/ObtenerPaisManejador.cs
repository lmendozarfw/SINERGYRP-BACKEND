using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ObtenerPaisConsulta(int Id) : ISolicitud<Resultado<PaisDto>>;

public sealed class ObtenerPaisManejador(IPaisRepositorio repositorio) : IManejadorSolicitud<ObtenerPaisConsulta, Resultado<PaisDto>>
{
    public async Task<Resultado<PaisDto>> Ejecutar(ObtenerPaisConsulta solicitud, CancellationToken ct)
    {
        var pais = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return pais is null
            ? Resultado<PaisDto>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.")
            : Resultado<PaisDto>.Ok(new PaisDto(pais.Id, pais.Codigo, pais.Nombre));
    }
}
