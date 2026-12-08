using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record ObtenerMunicipioConsulta(int Id) : ISolicitud<Resultado<MunicipioDto>>;

public sealed class ObtenerMunicipioManejador(IMunicipioRepositorio repositorio) : IManejadorSolicitud<ObtenerMunicipioConsulta, Resultado<MunicipioDto>>
{
    public async Task<Resultado<MunicipioDto>> Ejecutar(ObtenerMunicipioConsulta solicitud, CancellationToken ct)
    {
        var municipio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return municipio is null
            ? Resultado<MunicipioDto>.Falla(ErrorOperacion.NoEncontrado, "Municipio no encontrado.")
            : Resultado<MunicipioDto>.Ok(new MunicipioDto(municipio.Id, municipio.Codigo, municipio.Nombre, municipio.IdEstado));
    }
}
