using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Configuracion;

public sealed record ObtenerConfiguracionCxcConsulta(ContextoOperacion Contexto) : ISolicitud<ConfiguracionCxcRespuesta>;

public sealed class ObtenerConfiguracionCxcManejador(IConfiguracionCxcRepositorio repositorio)
    : IManejadorSolicitud<ObtenerConfiguracionCxcConsulta, ConfiguracionCxcRespuesta>
{
    public async Task<ConfiguracionCxcRespuesta> Ejecutar(ObtenerConfiguracionCxcConsulta solicitud, CancellationToken cancellationToken)
    {
        var configuracion = await repositorio.ObtenerPorOrganizacionAsync(solicitud.Contexto.OrganizacionId, cancellationToken);
        return configuracion is null ? ConfiguracionCxcRespuesta.Predeterminada() : GuardarConfiguracionCxcManejador.Mapa(configuracion);
    }
}
