using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ObtenerClienteDetalleConsulta(ContextoOperacion Contexto, int ClienteId)
    : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class ObtenerClienteDetalleManejador(IClienteRepositorio repositorio)
    : IManejadorSolicitud<ObtenerClienteDetalleConsulta, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        ObtenerClienteDetalleConsulta solicitud,
        CancellationToken cancellationToken)
    {
        var cliente = await repositorio.ObtenerDetalleAsync(
            solicitud.ClienteId,
            solicitud.Contexto.OrganizacionId,
            cancellationToken);

        return cliente is null
            ? Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.")
            : Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}
