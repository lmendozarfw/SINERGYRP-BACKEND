using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Autorizacion.CasosUso.Organizacion;

public sealed record ListarOrganizacionesSelectorSolicitud() : ISolicitud<ResultadoOperacion<ICollection<OrganizacionSelectorDto>>>;

public sealed class ListarOrganizacionesSelectorManejador
(
    IOrganizacionRepositorio repositorio
) : IManejadorSolicitud<ListarOrganizacionesSelectorSolicitud, ResultadoOperacion<ICollection<OrganizacionSelectorDto>>>
{
    public async Task<ResultadoOperacion<ICollection<OrganizacionSelectorDto>>> Ejecutar(ListarOrganizacionesSelectorSolicitud solicitud, CancellationToken ct)
    {
        var organizaciones = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = organizaciones.Select(o => new OrganizacionSelectorDto(o.Id, o.Nombre, o.Codigo)).ToList();
        return ResultadoOperacion<ICollection<OrganizacionSelectorDto>>.Ok(resultado);
    }
}