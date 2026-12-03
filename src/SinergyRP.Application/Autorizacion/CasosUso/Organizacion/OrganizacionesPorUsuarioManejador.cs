using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Autorizacion.CasosUso.Organizacion;

public sealed record OrganizacionesPorUsuarioSolicitud
(
    ContextoOperacion Contexto
) : ISolicitud<ICollection<OrganizacionSelectorDto>>;

public sealed class OrganizacionesPorUsuarioManejador
(
    IOrganizacionRepositorio repositorio
) : IManejadorSolicitud<OrganizacionesPorUsuarioSolicitud, ICollection<OrganizacionSelectorDto>>
{
    public async Task<ICollection<OrganizacionSelectorDto>> Ejecutar(OrganizacionesPorUsuarioSolicitud solicitud, CancellationToken ct)
    {
        var idUsuario = solicitud.Contexto.UsuarioId;
        var organizaciones = await repositorio.ObtenerPorUsuario(idUsuario, ct);
        return organizaciones.Select(o => new OrganizacionSelectorDto(o.Id, o.Nombre, o.Codigo)).ToList();
    }
}