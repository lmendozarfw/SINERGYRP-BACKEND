using SinergyRP.Application.Mediador;

public sealed record ListarUnidadesNegocioSelectorSolicitud(

) : ISolicitud<Resultado<ICollection<UnidadNegocioSelectorDto>>>;

public sealed class ListarUnidadesNegocioSelectorManejador(
    IUnidadNegocioRepositorio repositorio
) : IManejadorSolicitud<ListarUnidadesNegocioSelectorSolicitud, Resultado<ICollection<UnidadNegocioSelectorDto>>>
{
    public async Task<Resultado<ICollection<UnidadNegocioSelectorDto>>> Ejecutar(ListarUnidadesNegocioSelectorSolicitud solicitud, CancellationToken ct)
    {
        var unidadesNegocio = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = unidadesNegocio.Select(u => new UnidadNegocioSelectorDto(u.Id, u.Nombre)).ToList();
        return Resultado<ICollection<UnidadNegocioSelectorDto>>.Ok(resultado);
    }
}