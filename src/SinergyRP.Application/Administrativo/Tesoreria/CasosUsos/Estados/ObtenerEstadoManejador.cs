using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record ObtenerEstadoConsulta(int Id) : ISolicitud<ResultadoOperacion<EstadoDto>>;

public sealed class ObtenerEstadoManejador(IEstadoRepositorio repositorio) : IManejadorSolicitud<ObtenerEstadoConsulta, ResultadoOperacion<EstadoDto>>
{
    public async Task<ResultadoOperacion<EstadoDto>> Ejecutar(ObtenerEstadoConsulta solicitud, CancellationToken ct)
    {
        var estado = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        return estado is null
            ? ResultadoOperacion<EstadoDto>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.")
            : ResultadoOperacion<EstadoDto>.Ok(new EstadoDto(estado.Id, estado.Codigo, estado.Nombre, estado.IdPais));
    }
}
