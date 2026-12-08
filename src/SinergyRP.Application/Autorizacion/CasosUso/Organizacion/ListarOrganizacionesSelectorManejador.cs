using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Autorizacion.CasosUso.Organizacion;

public sealed record ListarOrganizacionesSelectorConsulta() : ISolicitud<Resultado<ICollection<OrganizacionSelectorDto>>>;

public sealed class ListarOrganizacionesSelectorManejador
(
    IOrganizacionRepositorio repositorio
) : IManejadorSolicitud<ListarOrganizacionesSelectorConsulta, Resultado<ICollection<OrganizacionSelectorDto>>>
{
    public async Task<Resultado<ICollection<OrganizacionSelectorDto>>> Ejecutar(ListarOrganizacionesSelectorConsulta solicitud, CancellationToken ct)
    {
        var organizaciones = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = organizaciones.Select(o => new OrganizacionSelectorDto(o.Id, o.Nombre, o.Codigo)).ToList();
        return Resultado<ICollection<OrganizacionSelectorDto>>.Ok(resultado);
    }
}