using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record ListarMunicipiosConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<IResultadoPaginado<MunicipioDto>>;

public sealed class ListarMunicipiosManejador(IMunicipioRepositorio repositorio) : IManejadorSolicitud<ListarMunicipiosConsulta, IResultadoPaginado<MunicipioDto>>
{
    public async Task<IResultadoPaginado<MunicipioDto>> Ejecutar(ListarMunicipiosConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return resultado.Mapear(m => new MunicipioDto(m.Id, m.Codigo, m.Nombre, m.IdEstado));
    }
}
