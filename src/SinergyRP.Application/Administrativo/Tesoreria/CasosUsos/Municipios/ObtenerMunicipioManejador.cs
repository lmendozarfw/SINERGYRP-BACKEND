using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record ObtenerMunicipioConsulta(int Id) : ISolicitud<ResultadoOperacion<MunicipioDto>>;

public sealed class ObtenerMunicipioManejador(IMunicipioRepositorio repositorio) : IManejadorSolicitud<ObtenerMunicipioConsulta, ResultadoOperacion<MunicipioDto>>
{
    public async Task<ResultadoOperacion<MunicipioDto>> Ejecutar(ObtenerMunicipioConsulta solicitud, CancellationToken ct)
    {
        var municipio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return municipio is null
            ? ResultadoOperacion<MunicipioDto>.Falla(ErrorOperacion.NoEncontrado, "Municipio no encontrado.")
            : ResultadoOperacion<MunicipioDto>.Ok(new MunicipioDto(municipio.Id, municipio.Codigo, municipio.Nombre, municipio.IdEstado));
    }
}
