using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record ListarEstadosSelectorConsulta(

) : ISolicitud<Resultado<ICollection<EstadoSelectorDto>>>;

public sealed class ListarEstadosSelectorManejador(
    IEstadoRepositorio repositorio
) : IManejadorSolicitud<ListarEstadosSelectorConsulta, Resultado<ICollection<EstadoSelectorDto>>>
{
    public async Task<Resultado<ICollection<EstadoSelectorDto>>> Ejecutar(ListarEstadosSelectorConsulta solicitud, CancellationToken ct)
    {
        var estados = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = estados.Select(e => new EstadoSelectorDto(e.Id, e.Nombre)).ToList();
        return Resultado<ICollection<EstadoSelectorDto>>.Ok(resultado);
    }
}