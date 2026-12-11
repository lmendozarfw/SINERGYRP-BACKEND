using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;

public sealed record ObtenerClasificacionClienteConsulta(ContextoOperacion Contexto, int Id)
    : ISolicitud<Resultado<ClasificacionClienteRespuesta>>;

public sealed class ObtenerClasificacionClienteManejador(IClasificacionClienteRepositorio repositorio)
    : IManejadorSolicitud<ObtenerClasificacionClienteConsulta, Resultado<ClasificacionClienteRespuesta>>
{
    public async Task<Resultado<ClasificacionClienteRespuesta>> Ejecutar(ObtenerClasificacionClienteConsulta solicitud, CancellationToken cancellationToken)
    {
        var clasificacion = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, cancellationToken);
        return clasificacion is null
            ? Resultado<ClasificacionClienteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Clasificación de cliente no encontrada.")
            : Resultado<ClasificacionClienteRespuesta>.Ok(ClasificacionClienteMapa.Desde(clasificacion));
    }
}
