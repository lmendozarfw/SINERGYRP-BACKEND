using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Autorizacion.CasosUso.Organizacion;

public sealed record OrganizacionesPorUsuarioConsulta
(
    ContextoOperacion Contexto
) : ISolicitud<Resultado<ICollection<OrganizacionSelectorDto>>>;

public sealed class OrganizacionesPorUsuarioManejador
(
    IOrganizacionRepositorio repositorio
) : IManejadorSolicitud<OrganizacionesPorUsuarioConsulta, Resultado<ICollection<OrganizacionSelectorDto>>>
{
    public async Task<Resultado<ICollection<OrganizacionSelectorDto>>> Ejecutar(OrganizacionesPorUsuarioConsulta solicitud, CancellationToken ct)
    {
        var idUsuario = solicitud.Contexto.UsuarioId;
        var organizaciones = await repositorio.ObtenerPorUsuario(idUsuario, ct);
        var resultado = organizaciones.Select(o => new OrganizacionSelectorDto(o.Id, o.Nombre, o.Codigo)).ToList();
        return Resultado<ICollection<OrganizacionSelectorDto>>.Ok(resultado);
    }
}