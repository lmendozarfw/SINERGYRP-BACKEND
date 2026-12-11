using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record ListarMunicipiosSelectorConsulta(
    int? EstadoId
) : ISolicitud<Resultado<ICollection<MunicipioSelectorDto>>>;

public sealed class ListarMunicipiosSelectorManejador(IMunicipioRepositorio repositorio) : IManejadorSolicitud<ListarMunicipiosSelectorConsulta, Resultado<ICollection<MunicipioSelectorDto>>>
{
    public async Task<Resultado<ICollection<MunicipioSelectorDto>>> Ejecutar(ListarMunicipiosSelectorConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerParaSelectorAsync(solicitud.EstadoId, ct);
        return Resultado<ICollection<MunicipioSelectorDto>>.Ok(resultado.Select(m => new MunicipioSelectorDto(m.Id, m.Nombre)).ToList());
    }
}
