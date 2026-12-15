using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;

public sealed record ListarTiposIvaSelectorConsulta(

) : ISolicitud<Resultado<ICollection<TipoIvaSelectorDto>>>;

public sealed class ListarTiposIvaSelectorManejador(
    ITipoIvaRepositorio repositorio
) : IManejadorSolicitud<ListarTiposIvaSelectorConsulta, Resultado<ICollection<TipoIvaSelectorDto>>>
{
    public async Task<Resultado<ICollection<TipoIvaSelectorDto>>> Ejecutar(ListarTiposIvaSelectorConsulta solicitud, CancellationToken ct)
    {
        var tiposIva = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = tiposIva.Select(t => new TipoIvaSelectorDto(
            t.Id,
            t.Nombre
        )).ToList();
        
        return Resultado<ICollection<TipoIvaSelectorDto>>.Ok(resultado);
    }
}