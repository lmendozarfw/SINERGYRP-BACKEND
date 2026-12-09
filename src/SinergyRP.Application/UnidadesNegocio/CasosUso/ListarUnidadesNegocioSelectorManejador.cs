using SinergyRP.Application.Mediador;
using SinergyRP.Application.UnidadesNegocio.CasosUso;


public sealed record ListarUnidadesNegocioSelectorConsulta(
    int IdOrganizacion
) : ISolicitud<Resultado<ICollection<UnidadNegocioSelectorDto>>>;

public sealed class ListarUnidadesNegocioSelectorManejador(
    IUnidadNegocioRepositorio repositorio
) : IManejadorSolicitud<ListarUnidadesNegocioSelectorConsulta, Resultado<ICollection<UnidadNegocioSelectorDto>>>
{
    public async Task<Resultado<ICollection<UnidadNegocioSelectorDto>>> Ejecutar(ListarUnidadesNegocioSelectorConsulta solicitud, CancellationToken ct)
    {
        var unidadesNegocio = await repositorio.ObtenerParaSelectorAsync(solicitud.IdOrganizacion, ct);
        var resultado = unidadesNegocio.Select(u => new UnidadNegocioSelectorDto(u.Id, u.Nombre)).ToList();
        return Resultado<ICollection<UnidadNegocioSelectorDto>>.Ok(resultado);
    }
}